using UnityEngine;
using System.IO;
using System.Linq;
using UnityEngine.SceneManagement;
public partial class FinderGame {
#if !FINDER_QA
    bool tour => false;
    void InitTour(){}
    void TourTick(){}
    void AutoInput(ref bool use, ref bool light){}
#else
    bool tour;
    static string path;
    static int next,expected;static bool checkedResume;
    float lastTarget; float testStart,lastJump,stamp,prevX;
    int stage; static bool fell;
    bool triggered;
    void InitTour(){
        tour=System.Array.IndexOf(System.Environment.GetCommandLineArgs(),"-finderCheck")>=0;
        if(!tour)return;
        Application.runInBackground=true;
        path=Path.GetFullPath(Path.Combine(Application.dataPath,"../../check"));
        Directory.CreateDirectory(path);testStart=Time.realtimeSinceStartup;
        QualitySettings.vSyncCount=0;Application.targetFrameRate=90;
        next=0;if(chapter>0||checkpoint>0)Show("");
        stamp=Time.time;
        if(chapter==0&&checkpoint==0)File.WriteAllText(path+"/tour.txt","Windows walkthrough\n");
        if(checkedResume&&chapter==0)Log("RESUME "+checkpoint+" leaves "+leaves.Count+" expected "+expected);
        Log("Loaded "+chapter+" width "+map.size.x+" objects "+items.Length);
    }
    void Log(string s)=>File.AppendAllText(path+"/tour.txt",s+"\n");
    void Shot(string title)=>StartCoroutine(Snap(title));
    System.Collections.IEnumerator Snap(string title){
        var target = RenderTexture.GetTemporary(Screen.width, Screen.height,24,RenderTextureFormat.ARGB32);
        view.targetTexture=target;
        view.Render();
        view.targetTexture=null;
        var old=RenderTexture.active;
        RenderTexture.active=target;
        Log("Resolution "+Screen.width+"x"+Screen.height);
        var pic=new Texture2D(Screen.width,Screen.height,TextureFormat.RGB24,false);
        pic.ReadPixels(new Rect(0,0,Screen.width,Screen.height),0,0);
        pic.Apply();
        RenderTexture.active=old;
        RenderTexture.ReleaseTemporary(target);
        if(pic){File.WriteAllBytes(path+"/"+title+".png",pic.EncodeToPNG());Destroy(pic);}
        yield break;
    }
    void TourTick(){
        if(!tour)return;
        if(chapter==0&&checkpoint==1&&!checkedResume){
            checkedResume=true;expected=leaves.Count;
            Save();Load(0,"resume");return;
        }
        float t=Time.realtimeSinceStartup-testStart;
        if(screen=="menu"&&t>.38f&&stage==0){Shot("Menu");stage++;}
        if(screen=="menu"&&t>1.1f){Show("");Time.timeScale=3;}
        if(screen=="end"||t>42||next>6){
            Log(screen=="end"?"COMPLETE "+chapter:"TIMEOUT "+chapter);
            if(chapter==2){Application.Quit();tour=false;}
            else{tour=false;SceneManager.LoadScene(chapter+1);}
        }
        if(running)Time.timeScale=3;
    }
    void AutoInput(ref bool use,ref bool light){
        float x=pos.x;
        int g=Mathf.Clamp((int)(x/30),0,layout.Length-1);
        float u=x-30*g;
        char kind=layout[g];
        pip.walk=1;pip.held=true;
        light=kind=='S'||(kind=='L'||kind=='V')&&u>=5||kind=='M'||(kind=='X'&&u>3)||kind=='A'&&u>14;
        bool jump=false;
        if(Time.time-stamp>1){
            stamp=Time.time;Log($"{kind} {x:F2} {pos.y:F2} ground={pip.grounded} lamp={pip.lamp} hearts={hearts} seed={seed}");
            if(Mathf.Abs(x-prevX)<.06f)next++;else next=0;prevX=x;
        }
        if(u>6.3f&&u<7.24f&&kind!='J'&&!triggered){Shot("Room"+chapter+"-"+g);triggered=true;}
        if(u<5)triggered=false;
        if(u>9&&u<9.4f&&stage!=g+11){stage=g+11;Shot("Leap"+chapter+"-"+g);}
        switch(kind){
            case 'J': jump=u>8&&u<10||u>17.65f&&u<19;break;
            case 'V':case 'X':case 'L':
                jump=kind=='V'&&u>2.3f&&u<4||u>7.1f&&u<8||u>11.05f&&u<12||u>15.39f&&u<16.8f||u>20.05f&&u<21;
                if(kind=='X'&&u>4)use=true;
                if(u>6 && u<21.5f){
                    float to=u<9?10.65f:u<13?15:u<17.7f?19.35f:23.7f;
                    if(!pip.grounded){
                        float dest=lastTarget;
                        pip.walk=Mathf.Clamp((dest-u)*1.8f,-1,1);
                    }else if(u>6.35f){
                        jump=true; lastTarget=to;
                    }
                }break;
            case 'B':case 'A':
                jump=groups[g].Any(o=>o.kind=="Plate"&&o.state==1)&&u<15;
                use=u>16;break;
            case 'C':use=true;jump=u>10.5f&&u<13;break;
            case 'S':jump=u>7.65f&&u<10||u>12.25f&&u<14;break;
            case 'K':case 'D':jump=u>3.25f&&u<6||u>8.65f&&u<11||kind=='K'&&u>14&&u<16;break;
            case 'T':
                var boat=groups[g].First(o=>o.kind=="Boat");
                if(u>8.8f&&u<10.1f){
                    if(boat.transform.position.x-g*30<13&&Mathf.Cos(Time.time*1.62f)>0)jump=true;
                    else if(pip.grounded)pip.walk=0;
                }
                if(u>10.5f&&u<19.5f){
                    float d=boat.transform.position.x-x;
                    if(pip.grounded&&u>15.85f)jump=true;
                    else if(u<15.8f) pip.walk=Mathf.Clamp(d*1.9f,-1,1);
                }
                break;
            case 'M':use=true;jump=u>9.4f&&u<11;break;
        }
        if(u>21.3f&&u<24&&g%2==1&&g<layout.Length-1)jump=true;
        if(g==layout.Length-1&&u>26.8f)use=true;
        if(chapter==0&&g==0&&!fell){
            jump=false;
            if(hearts==2){fell=true;Log("Fall recovered at "+pos.x+" hearts="+hearts);}
        }
        if(jump&&pip.grounded&&Time.time-lastJump>.25f){pip.jumpBuffer=.16f;lastJump=Time.time;}
    }
#endif
}
