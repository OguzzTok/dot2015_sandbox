using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;
using System.Linq;
using System.Collections.Generic;

public partial class FinderGame : MonoBehaviour
{
    public int chapter;
    public string layout;
    public Sprite[] icons;
    public Camera view;
    public Transform layers;
    public PipMotion pip;
    public Light2D lantern,sun;
    public Tilemap map;
    public AudioClip music;
    public bool running => screen=="";
    static string entry="menu";
    static int resume;
    string screen="menu", previous="menu", notice="";
    bool tr,seed,exhausted;
    float messageTime,energy=1,seconds;
    int hearts=3, checkpoint, total, lost, zone;
    HashSet<int> leaves=new();
    Relic[] items;
    Relic[][] groups;
    Vector2 pos=>pip.transform.position;
    Vector2 spawn=>new Vector2(checkpoint==0?4:checkpoint*30+2,1.02f);
    string T(string a,string b)=>tr?a:b;
    string[] Titles=>tr?new[]{"Fısıldayan Orman","Unutulmuş Harabeler","Kristal Derinlikleri"}:new[]{"The Whispering Woods","The Forgotten Ruins","The Crystal Depths"};
    static string Key(string k)=>(System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-finderCheck")>=0?"finder.test.":"finder.")+k;
    int Get(string k,int fallback=0)=>PlayerPrefs.GetInt(Key(k),fallback);
    void Set(string k,int value)=>PlayerPrefs.SetInt(Key(k),value);
    void Start(){
        tr=Get("tr",1)==1;
        Application.targetFrameRate=120;
        items=FindObjectsByType<Relic>().OrderBy(r=>r.id).ToArray();
        groups=Enumerable.Range(0,layout.Length).Select(i=>items.Where(r=>r.group==i).ToArray()).ToArray();
        total=items.Count(r=>r.kind=="Leaf");
        foreach(var r in items)r.Setup();
        StartEffects();
        SetupInterface();
        checkpoint=entry=="resume"?Mathf.Clamp(resume,0,layout.Length-1):0;
        if(entry=="resume"){
            foreach(var id in PlayerPrefs.GetString(Key("leaves"),"").Split(','))if(int.TryParse(id,out int n))leaves.Add(n);
            seconds=Get("time");lost=Get("lost");
        }
        foreach(var r in items){
            if(r.kind=="Leaf" && leaves.Contains(r.id)) r.gameObject.SetActive(false);
            if(r.kind=="Gate" && r.group<checkpoint)Open(r,false);
        }
        pip.ResetAt(spawn);zone=checkpoint;
        if(entry=="reset")resetNoticeUntil=Time.unscaledTime+3f;
        Show(entry=="menu"||entry=="reset"?"menu":entry=="resume"?"":"intro");
        if(entry=="new")Save();
        entry="menu";
        InitTour();
    }
    void Show(string next){
        screen=next; ResetFocus();Time.timeScale=running?1:0;
        pip.walk=0;pip.jumpBuffer=0;pip.held=false;
    }
    void Load(int n,string mode){
        entry=mode;resume=Get("cp");Time.timeScale=1;
        SceneManager.LoadScene(n);
    }
    void Save(){
        if(tour&&!(chapter==0&&checkpoint==1))return;
        Set("save",1);Set("level",chapter);Set("cp",checkpoint);
        Set("time",(int)seconds);Set("lost",lost);
        PlayerPrefs.SetString(Key("leaves"),string.Join(",",leaves));PlayerPrefs.Save();
    }
    void ResetProgress(){
        // Only delete progress for this profile. Audio, display and language are independent.
        foreach(string field in new[]{"save","level","cp","time","lost","leaves","open"})
            PlayerPrefs.DeleteKey(Key(field));
        for(int i=0;i<Titles.Length;i++)PlayerPrefs.DeleteKey(Key("best"+i));
        SaveSettings();
        // Reload even when called from pause, so quitting cannot save the old run again.
        Load(0,"reset");
    }
    void OnApplicationFocus(bool focused){
        if(focused||!running||tour||!pip)return;
        Save();
        Show("pause");
    }
    void OnApplicationQuit(){if(running||screen=="pause")Save();}
    void Message(string s){notice=s;messageTime=1.65f;}
    void Hit(bool fall,Relic hazard=null){
        if(transition>0 || !fall&&pip.hurt>0)return;
        hearts--;Sfx(3);Burst(pos,new Color(1,.33f,.25f),10);
        injury=Time.time;damagePoint=pos;
        if(hazard)hazard.timer=.45f;
        cause=fall?T("Düştün","You fell"):hazard.kind=="Thorn"?T("Diken","Thorns"):T("Gölge","Shadow");
        pip.hurt=1.45f;
        if(fall||hearts==0){
            lost++;
            ReturnToStone(false);
        }
    }
    void ReturnToStone(bool manual){
        transition=manual?.62f:1.14f;
        returning=true;
        if(manual)cause=T("Kontrol noktasına dönüyorsun","Returning to checkpoint");
        pip.walk=0;pip.held=false;pip.lamp=false;
        pip.GetComponent<Rigidbody2D>().simulated=false;
        messageTime=0;
    }
    void Retry(){
        if(hearts==0)hearts=3;
        pip.GetComponent<Rigidbody2D>().simulated=true;
        zone=checkpoint;
        view.transform.position=new Vector3(spawn.x+2.65f,2.17f,-10);
        pip.ResetAt(spawn);energy=1;exhausted=false;
        foreach(var r in groups[checkpoint]){
            if(r.kind=="Box"){r.body.position=r.home;r.body.linearVelocity=Vector2.zero;}
            if(r.kind=="Shade")r.transform.position=r.home;
        }
    }
    void Update(){
        var k=Keyboard.current;
        if(!running){ Navigate(k);return; }
        if(transition>0){
            transition-=Time.deltaTime;
            if(returning&&transition<=.31f){
                returning=false;Retry();pip.hurt=.9f;
                Burst(spawn,amber,9);Message(T("Kontrol noktasına döndün","Back at checkpoint"));
                Sfx(1);
            }
            return;
        }
        if(k==null&&!tour)return;
        bool use=false,light=false;
        if(!tour){
            if(k.escapeKey.wasPressedThisFrame){Save();Show("pause");return;}
            if(k.rKey.wasPressedThisFrame){ReturnToStone(true);return;}
            pip.walk=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
            pip.held=k.spaceKey.isPressed;
            if(k.spaceKey.wasPressedThisFrame)pip.jumpBuffer=.16f;
            use=k.eKey.wasPressedThisFrame;light=k.fKey.isPressed;
        }else AutoInput(ref use,ref light);
        float dt=Time.deltaTime;seconds+=dt;messageTime-=dt;
        if(exhausted&&energy>.42f){exhausted=false;Message(T("Fener hazır","Lantern ready"));}
        if(light&&!exhausted&&!pip.lamp)Sfx(2);
        pip.lamp=light&&!exhausted;
        energy=Mathf.Clamp01(energy+dt*(pip.lamp?-.145f:.245f));
        if(energy<=0&&!exhausted){exhausted=true;pip.lamp=false;Sfx(3);}
        if(pos.y< -2.36f){Hit(true);return;}
        if(pos.x<.5f)pip.ResetAt(new Vector2(.65f,1));
        if(pos.x>layout.Length*30-.4f)pip.ResetAt(new Vector2(layout.Length*30-.65f,1));
        zone=Mathf.Clamp((int)(pos.x/30),0,layout.Length-1);
        if(zone>checkpoint && pos.x>30*zone+1 && pip.grounded){
            checkpoint=zone;Save();Sfx(5);Burst(spawn,amber,12);
            Message(T("Kontrol noktası kaydedildi","Checkpoint saved"));
        }
        UpdateFeedback(dt);
        foreach(var r in items){
            if(!r.gameObject.activeSelf || Mathf.Abs(r.group-zone)>1)continue;
            Vector2 p=r.transform.position;float dist=Vector2.Distance(pos,p);
            float dx=Mathf.Abs(pos.x-p.x),dy=Mathf.Abs(pos.y-p.y);
            char puzzle=layout[r.group];
            switch(r.kind){
                case "Leaf":case "Seed":case "Key":
                    r.transform.position=r.home+Vector2.up*(.12f*Mathf.Sin(Time.time*3+r.id));
                    // Upper alcoves hide bonus leaves until the lantern is raised.
                    bool secret=r.kind=="Leaf" && r.home.x%30==25 && r.home.y>3;
                    if(secret){
                        if(pip.lamp&&dist<5)r.state=1;
                        r.face.enabled=r.state>0;
                        if(r.state==0)break;
                    }
                    if(dx<.68f&&dy<1.05f){
                        Burst(p,amber,7);r.gameObject.SetActive(false);Sfx(r.kind=="Leaf"?1:5);
                        if(r.kind=="Leaf"){leaves.Add(r.id);CatchLeaf(p);if(secret)Message(T("Gizli yaprak bulundu","Secret leaf found"));}
                        else if(r.kind=="Key"){Unlock(r.group);Message(T("Anahtar bulundu. Kapı açıldı.","Key found. Gate unlocked."));}
                        else {seed=true;Message(T("Kutsal tohum bulundu","Sacred seed found"));}
                    }break;
                case "Thorn": if(dx<1.12f && pos.y<p.y+1.14f)Hit(false,r);break;
                case "Shade":
                    float offset=pos.x-r.home.x;
                    bool repel=pip.lamp&&dist<4.9f;
                    float target=repel?(pos.x<p.x?2.5f:-2.5f):Mathf.Abs(offset)<3.6f?Mathf.Clamp(offset,-2.5f,2.5f):2.4f*Mathf.Sin(Time.time*1.5f+r.id);
                    r.transform.position=Vector2.MoveTowards(p,r.home+Vector2.right*target,dt*(repel?6:2.3f));
                    r.face.flipX=pos.x<p.x;r.face.color=r.timer>0?new Color(1,.42f,.36f):repel?new Color(.62f,.8f,1,.39f):Color.white;
                    if(!repel&&dx<.75f&&dy<1.08f)Hit(false,r);
                    break;
                case "Beam":
                    if(r.transform.localScale.x<2.3f)r.transform.localScale=new Vector3(2.46f,r.transform.localScale.y,1);
                    if(pip.lamp && dx<12)r.timer=.85f;
                    r.timer-=dt;r.box.enabled=r.timer>0;
                    r.face.color=new Color(1,1,1,.18f+.82f*Mathf.Clamp01(r.timer/.66f));
                    if(r.box.enabled&&Random.value<dt*5)Burst(p,amber,1);
                    break;
                case "Beacon":
                    if(puzzle=='C'&&r.home.x%30>5){
                        if(dist<1.7f&&use&&r.timer<=0&&GateLocked(r.group)){
                            r.timer=4.5f;Sfx(2);Burst(p,amber,9);
                        }
                        if(r.timer>0){
                            int left=Mathf.CeilToInt(r.timer);
                            r.timer-=dt;
                            if(left<=4&&left>1&&r.timer<left-1&&GateLocked(r.group))Tick();
                            if(r.timer<=0&&GateLocked(r.group)){Sfx(4);Message(T("Süre doldu. Taşı tekrar yak.","Time up. Relight the stone."));}
                        }
                        r.face.color=r.timer>0?amber:Color.white;
                    }else{
                        bool saved=r.group<=checkpoint;
                        r.face.color=saved?Color.white:new Color(.48f,.58f,.65f);
                        r.transform.GetChild(0).gameObject.SetActive(saved);
                    }
                    break;
                case "Plate":
                    if(r.state==0 && (puzzle=='D'?dx<1&&pos.y>p.y&&dy<1.03f:groups[r.group].Any(b=>b.kind=="Box"&&Mathf.Abs(b.transform.position.x-p.x)<.83f))){
                        r.state=1;r.face.color=Color.Lerp(amber,Color.white,.6f);r.transform.position+=Vector3.down*.11f;
                        Sfx(1);Burst(p,amber,8);Check(r.group);
                    }break;
                case "Mirror":
                    if(dist<1.75f&&use&&r.state!=2){
                        r.state=1;r.face.flipX=true;Sfx(1);Burst(p,Color.cyan,4);
                    }
                    if(dist<3 && pip.lamp && r.state==1){
                        r.state=2;r.face.color=new Color(.38f,1,.85f);Burst(p,Color.cyan,9);Sfx(2);
                        Reflect(r);Check(r.group);
                    }
                    break;
                case "Gate":
                    if(r.state==0&&puzzle=='C'){
                        bool on=groups[r.group].Any(a=>a.kind=="Beacon"&&a.timer>0);
                        // Proximity may delay closing an open gate, never unlock a closed one.
                        if(on)r.box.enabled=false;
                        if(!r.box.enabled){
                            if(pos.x>p.x+.2f)Open(r,false);
                            else if(!on&&dx>.85f)r.box.enabled=true;
                        }
                    }break;
                case "Door":
                    if(dx<2.1f){
                        if(seed&&use)Finish();
                    }break;
            }
        }
    }
    bool GateLocked(int g)=>groups[g].Any(a=>a.kind=="Gate"&&a.state==0);
    void Check(int g){
        if(groups[g].All(a=>a.kind=="Mirror"?a.state==2:a.kind!="Plate"||a.state==1))Unlock(g);
        else {
            int count=groups[g].Count(a=>a.kind=="Plate"&&a.state==1||a.kind=="Mirror"&&a.state==2);
            Message(T("Kilit","Lock")+"  "+count+" / 2");
        }
    }
    void Unlock(int g){foreach(var r in groups[g])if(r.kind=="Gate")Open(r,true);}
    void Open(Relic r,bool fx){
        r.state=1;r.box.enabled=false;
        if(!fx){r.timer=1;r.face.enabled=false;}
        if(fx){Burst(r.home,amber,10);Sfx(4);Message(T("Geçit açıldı","Gate opened"));}
    }
    void FixedUpdate(){
        if(!running)return;
        foreach(var b in items)if(b.kind=="Boat"){
            var dest=b.home+Vector2.right*(3.65f*Mathf.Sin(Time.fixedTime*1.62f));
            if(Mathf.Abs(pos.x-b.body.position.x)<1.85f&&Mathf.Abs(pos.y-b.home.y-1.21f)<.19f&&pip.grounded)
                pip.GetComponent<Rigidbody2D>().position+=dest-b.body.position;
            b.body.MovePosition(dest);
        }
    }
    void Finish(){
        if(!tour){
            Set("open",Mathf.Max(Get("open"),chapter+1));
            Set("best"+chapter,Mathf.Max(Get("best"+chapter),leaves.Count));
            if(chapter==2)Set("save",0);else{Set("level",chapter+1);Set("cp",0);Set("time",0);Set("lost",0);PlayerPrefs.SetString(Key("leaves"),"");}
            PlayerPrefs.Save();
        }
        Sfx(5);Show("end");
    }
}
