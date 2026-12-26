using UnityEngine;
using UnityEngine.InputSystem;
using System.Linq;

public partial class FinderGame {
    float transition,injury=-10,leafAt=-10;
    bool returning,walked,jumped;
    string cause;
    Vector2 damagePoint;
    readonly Vector2[] launches=new Vector2[5];
    readonly float[] picked={-10,-10,-10,-10,-10};
    int flight;
    Relic timerStone;
    string actionKey="",actionLabel="";
    Vector2 anchor;
    float cueAlpha;
    Texture2D shade,cap,call,marker,dash,clock,check,flame,warning,veil;
    void SetupInterface(){
        Texture2D Art(string name)=>Resources.Load<Texture2D>("Ink/"+name);
        shade=Art("Shade");cap=Art("Cap");call=Art("Call");marker=Art("Marker");
        dash=Art("Dash");clock=Art("Clock");check=Art("Check");flame=Art("Flame");
        warning=Art("Warning");veil=Art("Veil");
    }
    void CatchLeaf(Vector2 p){
        launches[flight]=p;picked[flight]=Time.time;
        flight=(flight+1)%picked.Length;leafAt=Time.time;
    }
    void UpdateFeedback(float dt){
        timerStone=null;
        foreach(var r in items){
            if(r.kind=="Gate"){
                // The gate sinks into the floor. Collision releases as soon as the lock is solved.
                bool open=!r.box.enabled;
                r.timer=Mathf.MoveTowards(r.timer,open?1:0,dt*2.35f);
                float slide=Mathf.SmoothStep(0,1,r.timer);
                r.face.enabled=slide<.998f;
                r.face.color=new Color(1,1,1,1-slide*slide);
                r.transform.position=r.home-Vector2.up*(2.42f*slide);
                r.transform.localScale=new Vector3(1.5f,1.8f*Mathf.Max(.005f,1-slide),1);
            }
            if(r.kind=="Thorn"||r.kind=="Shade"){
                r.timer=Mathf.Max(0,r.timer-dt);
                if(r.kind=="Thorn")r.face.color=r.timer>0?new Color(1,.56f,.27f):Color.white;
            }
            if(r.kind=="Beacon"&&r.timer>0&&r.group==zone&&GateLocked(zone))timerStone=r;
        }
    }
    void TickCues(float dt){
        if(!running||transition>0){cueAlpha=0;return;}
        walked|=Mathf.Abs(pip.walk)>.1f;
        jumped|=pip.held&&!pip.grounded;
        var (key,what,point)=ChooseCue();
        if(actionLabel!=what||key!=actionKey){
            cueAlpha=Mathf.MoveTowards(cueAlpha,0,dt*11);
            if(cueAlpha<=0){actionKey=key;actionLabel=what;anchor=point;}
        }else{
            anchor=point;
            cueAlpha=Mathf.MoveTowards(cueAlpha,1,dt*7);
        }
    }
    // Only the nearest useful action is shown. An already solved object has no prompt.
    (string,string,Vector2) ChooseCue(){
        float u=pos.x-zone*30;
        char puzzle=layout[zone];
        var local=groups[zone];
        (string,string,Vector2) None()=>("","",pos);
        (string,string,Vector2) At(string k,string text,float x,float y)=> (k,text,new Vector2(zone*30+x,y));
        if(Time.time-injury<.88f)return None();
        if(exhausted)return ("",T("Fener doluyor","Recharging"),pos+Vector2.up*1.48f);
        if(zone==layout.Length-1&&u>23){
            if(seed&&u>25.9f)return At("E",T("Geçitten gir","Enter"),28,4.7f);
            if(!seed)return At("",T("Tohumu al","Collect the seed"),26,2.2f);
        }
        if(puzzle=='J'){
            if(!walked&&u<6)return ("AD",T("Yürü","Move"),pos+Vector2.up*1.4f);
            if(pip.grounded&&u<9)return At("SPACE",T("Basılı tut ve zıpla","Hold to jump"),9.7f,3.65f);
            if(pip.grounded&&u>12&&u<19&&!jumped)return At("SPACE",T("Zıpla","Jump"),19,3.9f);
        }
        if(u>20&&u<27&&!GateLocked(zone)&&local.Any(r=>r.kind=="Leaf"&&r.home.x%30==25&&r.home.y>3&&r.state==0&&r.gameObject.activeSelf))
            return At("F",T("Gizli yaprak","Hidden leaf"),25,4.04f);
        foreach(var r in local){
            float x=r.home.x%30,dist=Vector2.Distance(pos,r.transform.position);
            if(!r.gameObject.activeSelf)continue;
            switch(r.kind){
            case "Mirror":
                if(r.state==2||dist>5.7f)break;
                if(r.state==1&&dist<3)return At("F",T("Işığı yansıt","Reflect light"),x,2.43f);
                if(r.state==1)return At("",T("Aynaya yaklaş","Approach mirror"),x,2.43f);
                if(dist<1.75f)return At("E",T("Aynayı çevir","Turn mirror"),x,2.43f);
                if(u<x-1.4f)return At("",T("Aynaya yaklaş","Approach mirror"),x,2.43f);
                break;
            case "Beacon":
                if(puzzle!='C'||x<5||r.timer>0||!GateLocked(zone))break;
                if(dist<1.7f)return At("E",T("Kapıyı aç","Open gate"),x,2.38f);
                if(dist<6.6f)return At("",T("Süreli kapı","Timed gate"),x,2.38f);
                break;
            case "Plate":
                if(r.state==1)break;
                if(puzzle=='D'&&Mathf.Abs(x-u)<7)return At("SPACE",T("Plakaya bas","Land on plate"),x,3.25f);
                if(puzzle!='D'&&u>1&&u<x+2){
                    var crate=local.First(o=>o.kind=="Box");
                    if(crate.transform.position.x<pos.x-1)return At("R",T("Kutuyu sıfırla","Reset crate"),x,2);
                    return ("D",T("Plakaya it","Push onto plate"),new Vector2(crate.transform.position.x,2.26f));
                }
                break;
            case "Shade":
                if(!pip.lamp&&u>=x-6.4f&&u<x+1.6f)return ("F",T("Gölgeyi uzaklaştır","Repel shadow"),(Vector2)r.transform.position+Vector2.up*.88f);
                break;
            case "Thorn":
                if(pip.grounded&&u<x&&x-u<5.4f)return At("SPACE",T("Dikenleri aş","Jump over thorns"),x,r.home.y+1.1f);
                break;
            case "Key":
                if(u<15&&u>3)return At("SPACE",T("Anahtara ulaş","Reach the key"),u<7?7.6f:13,u<7?3.65f:5.68f);
                break;
            case "Gate":
                if(r.state==0&&r.box.enabled&&Mathf.Abs(u-x)<2.6f){
                    if(puzzle=='C')return At("",T("Soldaki taşı yak","Light the stone on the left"),x,5);
                    if(puzzle=='K')return At("",T("Soldaki anahtarı al","Get the key on the left"),x,5);
                    return At("",T("Sol tarafta bir kilit kaldı","One lock remains to the left"),x,5);
                }break;
            }
        }
        if("LVX".Contains(puzzle.ToString())&&u<21.7f){
            if(!pip.lamp)return At("F",T("Köprü için basılı tut","Hold for light bridge"),Mathf.Max(8.9f,u+1.6f),puzzle=='V'?4:3.25f);
            if(pip.grounded&&u<8.2f)return At("SPACE",T("Fener açıkken zıpla","Jump with the light on"),10.4f,4.28f);
        }
        if(puzzle=='T'&&u<10&&pip.grounded){
            float boat=local.First(r=>r.kind=="Boat").transform.position.x-zone*30;
            return boat<14?At("SPACE",T("Sala atla","Jump aboard"),boat,2.35f):At("",T("Salı bekle","Wait for the ferry"),10,2.6f);
        }
        return None();
    }
    Vector2 Ui(Vector2 world){
        var v=view.WorldToScreenPoint(world);
        return new Vector2(640+(v.x-Screen.width*.5f)/scale,360+(Screen.height*.5f-v.y)/scale);
    }
    float KeyWidth(string key)=>key=="SPACE"?82:key=="AD"?72:key=="ESC"?54:34;
    void Key(string key,float x,float y,bool down=false){
        if(key=="AD"){Key("A",x,y);Key("D",x+38,y);return;}
        float w=KeyWidth(key);
        Blit(cap,x,y+(down?3:0),w,down?30:34,down?amber:Color.white);
        TextAt(key,x,y+(down?2:0),w,30,key.Length>1?14:18,ocean,true);
    }
    void Prompt(){
        if(cueAlpha<=0||actionLabel=="")return;
        Vector2 a=Ui(anchor);
        float keys=actionKey==""?0:KeyWidth(actionKey)+10;
        float width=keys+Measure(actionLabel,18,true)+38;
        float left=Mathf.Clamp(a.x-width/2,12,1268-width),top=Mathf.Clamp(a.y-68,104,587);
        if(Mathf.Abs(a.x-Ui(pos).x)<width*.5f+44)top=Mathf.Max(99,Mathf.Min(top,Ui(pos).y-136));
        top+=(1-cueAlpha)*5;
        alpha=cueAlpha;
        Blit(call,left,top,width,65,Color.white);
        if(keys>0)Key(actionKey,left+12,top+10,actionKey=="F"&&pip.lamp);
        TextAt(actionLabel,left+keys+14,top+1,width-keys-28,51,18,paper,true);
        alpha=1;
    }
    void Hud(){
        var pause=new Rect(1208,17,52,53);
        if(Event.current.type==EventType.MouseUp&&Event.current.button==0&&pause.Contains(Event.current.mousePosition)&&transition<=0){
            Save();Show("pause");Event.current.Use();return;
        }
        if(Event.current.type!=EventType.Repaint)return;

        float age=Time.time-injury;
        Blit(shade,-padX,-padY,1280+padX*2,142+padY,Color.white);
        for(int i=0;i<3;i++){
            float grow=i==hearts?Mathf.Clamp01(1-age*2)*9:0;
            Blit(icons[2].texture,32+i*37-grow,26-grow,31+grow*2,31+grow*2,i<hearts?Color.white:new Color(.45f,.66f,.71f,.55f));
        }
        float pulse=Mathf.Sin(Mathf.Clamp01((Time.time-leafAt-.37f)*3.6f)*Mathf.PI)*5;
        Icon(1,171-pulse,26-pulse,30+2*pulse,30+2*pulse);
        TextAt(leaves.Count.ToString(),208,21,40,41,22,paper,true,TextAnchor.MiddleLeft);
        TextAt("/ "+total,leaves.Count>9?242:226,24,60,37,16,mist,false,TextAnchor.MiddleLeft);
        if(seed)Icon(5,294,21,41,41);
        Blit(flame,33,66,16,21,Color.white);
        Blit(dash,54,72,112,9,new Color(.27f,.41f,.45f));
        if(energy>.015f)Blit(dash,54,72,112*energy,9,energy<.25f?coral:amber);
        Color glyph=pause.Contains(Event.current.mousePosition)?amber:paper;
        Panel(1226,32,5,19,glyph);Panel(1237,32,5,19,glyph);
        if(messageTime>0){
            alpha=Mathf.Clamp01(messageTime*3);
            float w=Measure(notice,18,true);
            if(notice.Contains("kaydedildi")||notice.Contains("saved"))Blit(check,1194-w-37,30,24,24,Color.white);
            TextAt(notice,546,23,648,38,18,paper,true,TextAnchor.MiddleRight);
            alpha=1;
        }
        if(timerStone&&timerStone.timer>0){
            float f=timerStone.timer/4.5f;
            Blit(clock,528,21,37,40,Color.white);
            Blit(dash,574,38,120,9,ocean);
            Blit(dash,574,38,120*f,9,f<.35f?coral:amber);
            TextAt(timerStone.timer.ToString("0.0"),702,22,55,38,21,f<.35f?coral:paper,true);
        }
        for(int i=0;i<picked.Length;i++){

            float a=(Time.time-picked[i])/.48f;
            if(a<0||a>=1)continue;
            var q=Vector2.Lerp(Ui(launches[i]),new Vector2(186,41),a*a);
            q.y-=Mathf.Sin(a*Mathf.PI)*56;
            Icon(1,q.x-14,q.y-14,28,28);
        }
        if(age<.5f)Blit(warning,-padX,-padY,1280+2*padX,720+2*padY,new Color(1,1,1,.65f*(1-age*2)));
        if(transition>0){
            float f=returning?Mathf.InverseLerp(.66f,.31f,transition):transition/.31f;
            Panel(-padX,-padY,1280+2*padX,720+2*padY,new Color(.022f,.095f,.13f,f));
            if(returning){
                Panel(-padX,-padY,1280+2*padX,720+2*padY,new Color(.022f,.095f,.13f,.68f));
                TextAt(cause,260,292,760,58,32,paper,true);
                if(age<1.24f)Line(hearts==0?T("Canların bitti. Kontrol noktasına dönüyorsun.","Out of hearts. Returning to checkpoint."):T("Bir can kaybettin","One heart lost"),356,20);
            }
        }else if(age<.85f){
            var a=Ui(damagePoint);alpha=Mathf.Clamp01((.85f-age)*3);
            float y=Mathf.Clamp(a.y-108-age*32,115,570);
            Blit(call,a.x-76,y,152,60,Color.white);Icon(2,a.x-60,y+12,23,23);
            TextAt("−1   "+cause,a.x-40,y+3,108,41,17,paper,true);alpha=1;
        }else Prompt();
    }
}
