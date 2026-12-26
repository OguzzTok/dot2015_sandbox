using UnityEngine;
using UnityEngine.InputSystem;

public partial class FinderGame {
    Color ocean=new Color(.024f,.106f,.135f,.91f);
    Color paper=new Color(1,.969f,.83f);
    GUIStyle label;
    void Panel(float x,float y,float w,float h,Color c){
        GUI.color=c;GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture);GUI.color=Color.white;
    }
    void Icon(int i,float x,float y,float w,float h){
        GUI.DrawTexture(new Rect(x,y,w,h),icons[i].texture,ScaleMode.ScaleToFit);
    }
    void TextAt(string s,float x,float y,float width,float height,int size,Color c,bool bold=false,TextAnchor anchor=TextAnchor.MiddleCenter){
        label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.fontSize=size;label.normal.textColor=label.hover.textColor=label.active.textColor=label.focused.textColor=c;label.alignment=anchor;
        GUI.Label(new Rect(x,y,width,height),s,label);
    }
    void Line(string s,float y,int size=22,bool bold=false)=>TextAt(s,0,y,1280,42,size,paper,bold);
    bool Button(string s,float y,bool main=false,float x=472,float w=336,bool active=true){
        var rect=new Rect(x,y,w,47);
        bool hover=active&&rect.Contains(Event.current.mousePosition);
        Panel(x,y,w,47,hover?paper:main&&active?amber:new Color(.045f,.22f,.25f,.91f));
        TextAt(s,x,y,w,47,20,hover||main&&active?ocean:active?paper:Color.gray,true);
        if(active&&GUI.Button(rect,GUIContent.none,GUIStyle.none)){Sfx(1);return true;}
        return false;
    }
    void Back(){
        switch(screen){
            case "settings":SaveOptions();Show(previous);break;
            case "credits":case "levels":case "confirm":Show("menu");break;
            case "pause":case "intro":Show("");break;
        }
    }
    void SaveOptions(){
        Set("tr",tr?1:0);Set("main",Mathf.RoundToInt(master*100));Set("music",Mathf.RoundToInt(volume*100));
        Set("effects",Mathf.RoundToInt(effects*100));PlayerPrefs.Save();
    }
    void Slider(string name,ref float f,int y){
        TextAt(name,409,y,250,34,19,paper,false,TextAnchor.MiddleLeft);
        f=GUI.HorizontalSlider(new Rect(620,y+10,190,24),f,0,1);
        TextAt(Mathf.RoundToInt(f*100).ToString(),810,y,66,32,18,amber);
    }
    void OnGUI(){
        if(label==null)label=new GUIStyle(GUI.skin.label){wordWrap=true,padding=new RectOffset()};
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        GUI.matrix=Matrix4x4.TRS(new Vector3((Screen.width-1280*scale)/2,(Screen.height-720*scale)/2,0),Quaternion.identity,Vector3.one*scale);
        if(running){
            Panel(24,24,239,67,ocean);
            for(int i=0;i<hearts;i++)Icon(2,39+i*35,34,29,29);
            Icon(1,159,33,28,28);TextAt(leaves.Count+" / "+total,187,29,68,35,18,paper,true);
            Panel(41,72,204,6,new Color(.3f,.39f,.39f));Panel(41,72,energy*204,6,amber);
            Panel(965,24,291,43,ocean);
            TextAt("0"+(chapter+1)+"    /    "+Titles[chapter],965,24,291,43,17,paper,true);
            if(seed)Icon(5,917,22,47,47);
            if(messageTime>0){Panel(443,86,394,46,ocean);TextAt(notice,443,86,394,46,19,amber,true);}
            if(hint!="" && (pos.x%30<27||pos.x>layout.Length*30-4)){
                float w=Mathf.Min(1190,labelWidth(hint)+64);Panel(640-w/2,640,w,47,ocean);
                TextAt(hint,640-w/2,640,w,47,18,paper);
            }
            return;
        }
        Panel(-1400,-900,4200,2400,new Color(.015f,.085f,.12f,screen=="menu"?.29f:.56f));
        if(screen=="menu"){
            Panel(391,42,498,635,new Color(.018f,.106f,.128f,.83f));
            Icon(0,336,77+Mathf.Sin(Time.unscaledTime*1.5f)*3,608,158);
            bool save=Get("save")==1;
            float y=259;
            if(save){if(Button(T("Devam Et","Continue"),y,true))Load(Get("level"),"resume");y+=56;}
            if(Button(T("Yeni Oyun","New Game"),y,!save)){if(save)Show("confirm");else Load(0,"new");}
            if(Button(T("Bölüm Seç","Level Select"),y+56))Show("levels");
            if(Button(T("Ayarlar","Settings"),y+112)){previous="menu";Show("settings");}
            if(Button(T("Emeği Geçenler","Credits"),y+168))Show("credits");
            if(Button(T("Çıkış","Quit"),y+224))Application.Quit();
            if(Button(tr?"TR   /   en":"tr   /   EN",600,false,567,146)){tr=!tr;SaveOptions();}
            return;
        }
        Panel(328,76,624,568,ocean);
        Icon(1,619,106,42,42);
        switch(screen){
            case "intro":
                Line("0"+(chapter+1)+"   /   "+Titles[chapter],171,31,true);
                string[] story=tr?new[]{"Ormanın ışığı söndü. Üç tohum kayıp.\nPip, fenerinle ilk izi bul.","Kayıp şehrin taşları ışığı hatırlıyor.\nİkinci tohum kemerlerin ardında.","Son tohum kristallerin arasında uyuyor.\nOrmanı yeniden uyandır."}:new[]{"The forest has gone dark. Three seeds are missing.\nPip, find the first trail with your lantern.","The stones of a lost city remember light.\nLook beyond the arches for the second seed.","The last seed sleeps among crystals.\nBring the forest back to life."};
                TextAt(story[chapter],350,243,580,100,21,paper);
                Line(T("A / D   Hareket      SPACE   Zıpla      F   Fener","A / D   Move      SPACE   Jump      F   Lantern"),378,18);
                Line(T("E   Etkileşim      R   Yeniden dene      ESC   Duraklat","E   Interact      R   Retry      ESC   Pause"),421,18);
                if(Button(T("Yola Çık","Set Out"),528,true))Show("");break;
            case "confirm":
                Line(T("Yeni Oyun","New Game"),189,32,true);
                Line(T("Mevcut kontrol noktan değişecek.","Your current checkpoint will be replaced."),293,20);
                if(Button(T("Baştan Başla","Start Over"),391,true))Load(0,"new");
                if(Button(T("Geri","Back"),455))Back();break;
            case "pause":
                Line(T("Duraklatıldı","Paused"),173,31,true);
                Line(T("A / D   Hareket     SPACE   Zıpla     E   Etkileşim     F   Fener","A / D   Move     SPACE   Jump     E   Interact     F   Lantern"),242,17);
                if(Button(T("Devam Et","Resume"),312,true))Show("");
                if(Button(T("Kontrol Noktasına Dön","Return to Checkpoint"),372)){Retry();Show("");}
                if(Button(T("Ayarlar","Settings"),432)){previous="pause";Show("settings");}
                if(Button(T("Ana Menü","Main Menu"),492)){Save();Load(0,"menu");}break;
            case "settings":
                Line(T("Ayarlar","Settings"),151,30,true);
                if(Button(tr?"Dil     ·     Türkçe":"Language     ·     English",222))tr=!tr;
                Slider(T("Ana Ses","Master"),ref master,291);Slider(T("Müzik","Music"),ref volume,333);Slider(T("Efektler","Effects"),ref effects,375);
                if(Button(Screen.fullScreen?T("Pencereye Geç","Windowed"):T("Tam Ekran","Full Screen"),431,false,400,226))Screen.fullScreen=!Screen.fullScreen;
                if(Button(Screen.width+" × "+Screen.height,431,false,644,226)){
                    int w=Screen.width<1280?1280:Screen.width<1600?1600:Screen.width<1920?1920:960;
                    Screen.SetResolution(w,w*9/16,Screen.fullScreen);
                }
                if(Button(T("Kaydet ve Dön","Save & Back"),530,true))Back();break;
            case "levels":
                Line(T("Bölüm Seç","Level Select"),171,30,true);
                for(int i=0;i<3;i++){
                    bool ok=Get("open")>=i;
                    if(Button("0"+(i+1)+"    "+(ok?Titles[i]:T("Kilitli","Locked")),252+i*65,false,455,370,ok))Load(i,"new");
                }
                Line(T("Seçilen bölüm mevcut kayıt noktasını değiştirir.","Selecting a chapter replaces the current checkpoint."),448,16);
                if(Button(T("Geri","Back"),528))Back();break;
            case "credits":
                Line("The Finder",173,32,true);Line("OguzzTok",245,26,true);
                Line(T("Oyun geliştirme projesi   /   Unity 2D","Game development project   /   Unity 2D"),307,19);
                Line(T("Kod ve çizimler   ·   OpenAI Codex ile üretildi","Code and artwork   ·   Created with OpenAI Codex"),367,18);
                Line(T("Müzik ve efektler   ·   OpenAI Sound","Music and effects   ·   OpenAI Sound"),407,18);
                if(Button(T("Geri","Back"),529))Back();break;
            case "end":
                Line(chapter==2?T("Orman yeniden uyandı","The forest awakens"):T("Tohum bulundu","Seed recovered"),167,32,true);
                for(int i=0;i<=chapter;i++)Icon(5,606-chapter*47+i*94,249,68,68);
                Line(T("Altın yapraklar     ","Golden leaves     ")+leaves.Count+" / "+total,350);
                Line(T("Süre     ","Time     ")+((int)seconds/60)+":"+((int)seconds%60).ToString("00")+T("       Yeniden doğuş     ","       Respawns     ")+lost,404,18);
                if(Button(chapter==2?T("Ana Menü","Main Menu"):T("Sonraki Bölüm","Next Chapter"),518,true))Load((chapter+1)%3,chapter==2?"menu":"new");break;
        }
    }
    float labelWidth(string s){label.fontSize=18;label.fontStyle=FontStyle.Normal;return label.CalcSize(new GUIContent(s)).x;}
}
