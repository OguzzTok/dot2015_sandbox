using UnityEngine;
using System.Collections.Generic;

public partial class FinderGame {
    AudioSource score,sounds;
    AudioClip[] fx=new AudioClip[7];
    float master,volume,effects;
    Color amber=new Color(1,.76f,.21f);
    SpriteRenderer halo;
    struct Spark {public Transform t;public Vector2 velocity;public float duration,life,size;}
    Spark[] pool=new Spark[210];
    Transform[] motes=new Transform[34];
    int index;
    SpriteRenderer Paint(Sprite s,Vector3 p,Color tint,float width,int order){
        var t=new GameObject("Glimmer").AddComponent<SpriteRenderer>();
        t.sprite=s;t.sortingOrder=order;t.color=tint;t.transform.position=p;
        t.transform.localScale=Vector3.one*width/s.bounds.size.x;return t;
    }
    void StartEffects(){
        master=Get("main",80)*.01f;volume=Get("music",50)*.01f;effects=Get("effects",82)*.01f;
        score=gameObject.AddComponent<AudioSource>();sounds=gameObject.AddComponent<AudioSource>();
        score.loop=true;score.clip=music;score.volume=master*volume;score.Play();
        for(int i=0;i<7;i++)fx[i]=Resources.Load<AudioClip>("Fx"+i);
        halo=Paint(icons[4],pos,new Color(1,.65f,.08f,.88f),3,17);
        pip.GetComponent<SpriteRenderer>().sharedMaterial=halo.sharedMaterial;
        foreach(Transform d in GameObject.Find("Understory").transform){
            var s=d.GetComponent<SpriteRenderer>();
            if(d.name=="Vine"){
                if(chapter==2||Mathf.Repeat(d.position.x*9.618f,1)<.37f)s.enabled=false;
                else if(chapter==1)s.color=new Color(1,.65f,.49f);
                d.localScale*=.75f;d.position+=Vector3.up*.2f;
            }else if(chapter==1)s.color=new Color(1,.77f,.51f);
        }
        Water();
        for(int i=0;i<motes.Length;i++)motes[i]=Paint(icons[i%4==0?3:4],pos,new Color(1,.93f,.5f,.85f),i%4==0?.09f:.205f,-9).transform;
        foreach(var r in items){
            if(r.kind=="Leaf"||r.kind=="Seed"||r.kind=="Door"||r.kind=="Beacon"){
                var glow=Paint(icons[4],r.home,new Color(1,.71f,.1f,.53f),r.kind=="Leaf"?1.65f:3.4f,6);
                glow.transform.SetParent(r.transform);
            }
        }
    }
    Transform lake;
    SpriteRenderer[] ripples=new SpriteRenderer[46];
    void Water(){
        lake=new GameObject("Stream").transform;
        var surface=Sprite.Create(Texture2D.whiteTexture,new Rect(0,0,Texture2D.whiteTexture.width,Texture2D.whiteTexture.height),Vector2.one*.5f,Texture2D.whiteTexture.width);
        var water=Paint(surface,new Vector3(0,-4.23f),new Color(.06f,.26f,.38f,.84f),26,-38);
        water.transform.localScale=new Vector3(26,4,1);water.transform.SetParent(lake);
        for(int j=0;j<ripples.Length;j++){
            var r=Paint(surface,Vector2.zero,Color.white,1,-36);
            r.transform.SetParent(lake);ripples[j]=r;
            r.transform.localScale=new Vector3(.2f+Random.value*1.5f,.015f+Random.value*.023f,1);
        }
    }
    public void Sfx(int i){
        if(fx[i]){sounds.pitch=i==0?1.7f:i==4?.7f:Random.Range(.92f,1.08f);
            sounds.PlayOneShot(fx[i],master*effects*(i==6?.46f:1));}
    }
    public void Dust()=>Burst(pos+Vector2.down*.85f,new Color(1,.96f,.77f,.76f),6);
    void Burst(Vector2 p,Color color,int count){
        for(int j=0;j<count;j++){
            ref Spark a=ref pool[index++%pool.Length];
            if(!a.t)a.t=Paint(icons[3],p,color,.15f,24).transform;
            a.t.position=p;a.t.GetComponent<SpriteRenderer>().color=color;
            a.life=a.duration=Random.Range(.28f,.88f);a.velocity=Random.insideUnitCircle*3+Vector2.up*2;
            a.size=Random.Range(.22f,.59f);
        }
    }
    void Reflect(Relic r){
        Vector2 delta=new Vector2(1,1);
        foreach(var gate in groups[r.group])if(gate.kind=="Gate")delta=gate.home-r.home;
        var line=Paint(icons[4],r.home+delta*.5f,new Color(.68f,1,1,.84f),1,3);
        line.transform.localScale=new Vector3(delta.magnitude*.88f,.125f,1);
        line.transform.rotation=Quaternion.Euler(0,0,Mathf.Atan2(delta.y,delta.x)*Mathf.Rad2Deg);
    }
    void LateUpdate(){
        float t=Time.unscaledTime,dt=Time.unscaledDeltaTime;
        bool menu=screen=="menu"||screen=="settings"||screen=="levels"||screen=="credits"||screen=="confirm";
        bool cover=menu&&(screen!="settings"||previous=="menu");
        float half=Mathf.Min(11.9f,(cover?3.32f:5.625f)*view.aspect);
        view.orthographicSize=half/view.aspect;
        float cx=Mathf.Clamp(pos.x+2.65f,half,layout.Length*30-half);
        if(cover)cx=half;
        float cy=cover?1.86f:2.17f+Mathf.Clamp((pos.y-2)*.4f,0,1.65f);
        Vector3 target=new Vector3(cx,cy,-10);
        view.transform.position=cover||transition>0||Vector3.Distance(view.transform.position,target)>9?target:Vector3.Lerp(view.transform.position,target,1-Mathf.Exp(-dt*6.5f));
        Vector3 c=view.transform.position;
        lake.position=new Vector3(c.x,0);
        for(int j=0;j<ripples.Length;j++){
            float x=Mathf.Repeat(j*9.37f+t*.2f-c.x*.65f,23)-11.5f;
            var r=ripples[j];
            r.transform.localPosition=new Vector3(x,-2.24f-Mathf.Repeat(j*.734f,1.3f)+.016f*Mathf.Sin(t*3+j),0);
            r.color=Color.Lerp(new Color(.56f,.88f,1,.32f),amber,Mathf.Clamp01(1-Mathf.Abs(c.x+x-pos.x)/2.6f));
        }
        for(int i=0;i<7;i++){
            float speed=i==0?0:i<=3?.138f:.378f;
            layers.GetChild(i).position=new Vector3(c.x+(i==0?0:((i-1)%3-1)*24+12-Mathf.Repeat(c.x*speed+12,24)),c.y-(c.y-2)*speed,0);
        }
        lantern.transform.position=pos+new Vector2(pip.direction*.618f,pip.lamp&&pip.grounded&&pip.walk==0?.05f:-.18f);
        lantern.transform.position+=Vector3.down*.41f;
        lantern.pointLightOuterRadius=pip.lamp?6.5f:3.3f;
        lantern.intensity=(pip.lamp?1.62f:.95f)+Mathf.Sin(t*6)*.13f;
        halo.transform.position=lantern.transform.position;
        halo.transform.localScale=Vector3.one*((pip.lamp?4.6f:2.25f)+.13f*Mathf.Sin(t*4));
        if(cover)pip.GetComponent<SpriteRenderer>().sprite=pip.frames[t%3<.12f?9:8];
        for(int i=0;i<motes.Length;i++){
            motes[i].position=new Vector3(c.x-12+Mathf.Repeat(i*13.67f+.15f*t-c.x*.55f,24),c.y-6+Mathf.Repeat(i*5.62f+t*.19f+.3f*Mathf.Sin(t+i),12),0);
        }
        for(int i=0;i<pool.Length;i++){
            ref Spark a=ref pool[i];if(a.life<=0)continue;
            a.life-=dt;a.velocity.y-=dt*5.4f;a.t.position+=(Vector3)a.velocity*dt;
            a.t.localScale=Vector3.one*(Mathf.Max(0,a.life)/a.duration*a.size);
        }
        if(screen=="end" && chapter==2){
            sun.intensity=Mathf.MoveTowards(sun.intensity,1.5f,dt*.33f);
            if(Random.value<dt*10)Burst(pos+Random.insideUnitCircle*4,amber,1);
        }
        float mix=screen=="pause"||transition>0?.38f:screen=="settings"?.7f:1;
        score.volume=Mathf.MoveTowards(score.volume,master*volume*mix,dt*1.9f);
        TickCues(dt);
        TourTick();
    }
}
