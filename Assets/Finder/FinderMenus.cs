using UnityEngine;
using UnityEngine.InputSystem;

public partial class FinderGame {
    readonly Color ocean=new Color(.024f,.106f,.135f),paper=new Color(1,.969f,.846f),
        mist=new Color(.73f,.84f,.80f),coral=new Color(1,.54f,.37f);
    GUIStyle label;
    float scale,padX,padY,alpha=1;
    int pick,ordinal;
    bool accept;
    Vector2 pointer;
    static readonly int[] widths={960,1280,1600,1920};
    bool listOpen;
    int highlighted;
    int pendingChapter=-1;
    const int ResolutionRow=5;
    const int ResetRow=7;
    float resetNoticeUntil;
    void ResetFocus(){ pick=0; accept=listOpen=false; }
    static string Dimensions(int w)=>w+" × "+w*9/16;
    static void SetDisplay(int width,bool full){
        Screen.SetResolution(width,width*9/16,full?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
    }
    // Apply once per launch, including upgrades from the old windowed player.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void RestoreDisplay(){
#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        int width=PlayerPrefs.GetInt(Key("displayWidth"),1920);
        if(System.Array.IndexOf(widths,width)<0)width=1920;
        SetDisplay(width,PlayerPrefs.GetInt(Key("fullscreen"),1)!=0);
#endif
    }
    int Choices(){
        switch(screen){
            case "menu":return Get("save")==1?7:6;
            case "pause":return 4;
            case "settings":return ResetRow+1;
            case "levels":return Mathf.Min(Get("open")+1,3)+1;
            case "reset":case "confirm":return 2;
            default:return 1;
        }
    }
    void Navigate(Keyboard k){
        if(k==null)return;
        if(k.escapeKey.wasPressedThisFrame){
            if(listOpen){listOpen=false;accept=false;Tick();}else Back();
            return;
        }
        if(listOpen){
            int beforeRow=highlighted;
            if(k.upArrowKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame)highlighted=(highlighted+widths.Length-1)%widths.Length;
            if(k.downArrowKey.wasPressedThisFrame||k.sKey.wasPressedThisFrame)highlighted=(highlighted+1)%widths.Length;
            if(beforeRow!=highlighted)Tick();
            if(k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame)SelectResolution(highlighted);
            return;
        }
        int n=Choices(),before=pick;
        if(k.upArrowKey.wasPressedThisFrame||k.wKey.wasPressedThisFrame)pick=(pick+n-1)%n;
        if(k.downArrowKey.wasPressedThisFrame||k.sKey.wasPressedThisFrame)pick=(pick+1)%n;
        if(pick!=before)Tick();
        if(screen=="settings"&&(pick==0||pick==4)&&(k.leftArrowKey.wasPressedThisFrame||k.rightArrowKey.wasPressedThisFrame))accept=true;
        if(screen=="settings"&&pick>=1&&pick<=3){
            float d=(k.rightArrowKey.wasPressedThisFrame?1:0)-(k.leftArrowKey.wasPressedThisFrame?1:0);
            if(pick==1)master=Mathf.Clamp01(master+d*.05f);
            if(pick==2)volume=Mathf.Clamp01(volume+d*.05f);
            if(pick==3)effects=Mathf.Clamp01(effects+d*.05f);
        }
        if(k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame)accept=true;
    }
    void Tick(){if(fx[6])sounds.PlayOneShot(fx[6],master*effects*.39f);}
    void RequestStart(int index){
        if(Get("save")!=1){Load(index,"new");return;}
        pendingChapter=screen=="levels"?index:-1;
        Show("confirm");
    }
    void Back(){
        switch(screen){
            case "settings":SaveSettings();Show(previous);break;
            case "reset":Show("settings");pick=ResetRow;break;
            case "confirm":
                Show(pendingChapter<0?"menu":"levels");
                pick=pendingChapter<0?1:pendingChapter;
                break;
            case "credits":case "levels":Show("menu");break;
            case "pause":case "intro":Show("");break;
        }
    }
    void SaveSettings(){
        Set("displayWidth",Screen.width);Set("fullscreen",Screen.fullScreen?1:0);
        SaveOptions();
    }
    void SaveOptions(){
        Set("tr",tr?1:0);Set("main",Mathf.RoundToInt(master*100));Set("music",Mathf.RoundToInt(volume*100));
        Set("effects",Mathf.RoundToInt(effects*100));PlayerPrefs.Save();
    }
    void Blit(Texture2D image,float x,float y,float w,float h,Color tint){
        tint.a*=alpha;GUI.color=tint;GUI.DrawTexture(new Rect(x,y,w,h),image);GUI.color=Color.white;
    }
    void Panel(float x,float y,float w,float h,Color c)=>Blit(Texture2D.whiteTexture,x,y,w,h,c);
    void Icon(int i,float x,float y,float w,float h)=>Blit(icons[i].texture,x,y,w,h,Color.white);
    float Measure(string s,int size,bool bold){
        label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.fontSize=size;
        return label.CalcSize(new GUIContent(s)).x;
    }
    void TextAt(string s,float x,float y,float width,float height,int size,Color c,bool bold=false,TextAnchor anchor=TextAnchor.MiddleCenter){
        c.a*=alpha;label.fontStyle=bold?FontStyle.Bold:FontStyle.Normal;label.fontSize=size;
        label.normal.textColor=label.hover.textColor=label.active.textColor=label.focused.textColor=c;
        label.alignment=anchor;
        GUI.Label(new Rect(x,y,width,height),s,label);
    }
    void Line(string s,float y,int size=22,bool bold=false)=>TextAt(s,0,y,1280,42,size,paper,bold);
    void Heading(string s)=>TextAt(s,265,81,750,80,39,paper,true);
    bool Focusable(Rect rect,int id){
        var e=Event.current;
        if(!listOpen&&rect.Contains(e.mousePosition)&&(e.mousePosition-pointer).sqrMagnitude>.2f&&pick!=id){
            pick=id;Tick();
        }
        return pick==id;
    }
    bool Choice(string s,float y,float x=640,bool active=true,int size=25,float w=460,bool warningAction=false){
        var rect=new Rect(x-w/2,y,w,50);
        bool on=active&&Focusable(rect,ordinal++);
        float half=Measure(s,size,true)/2;
        if(on)Blit(marker,x-half-39,y+11,28,28,Color.white);
        TextAt(s,rect.x,y,w,50,size,on?amber:warningAction?coral:active?paper:new Color(.57f,.65f,.65f),true);
        if(!active||listOpen)return false;
        var e=Event.current;
        bool click=e.type==EventType.MouseUp&&e.button==0&&rect.Contains(e.mousePosition);
        if(click||on&&accept&&e.type==EventType.Repaint){
            if(click)e.Use();
            accept=false;Sfx(1);return true;
        }
        return false;
    }
    void Slider(string name,ref float f,int y){
        var rect=new Rect(378,y,524,48);
        int id=ordinal++;
        bool on=Focusable(rect,id);
        var e=Event.current;
        if(!listOpen&&(e.type==EventType.MouseDrag||e.type==EventType.MouseDown)&&rect.Contains(e.mousePosition)){
            f=Mathf.Clamp01((e.mousePosition.x-585)/236);pick=id;e.Use();
        }
        TextAt(name,387,y,190,48,20,on?amber:paper,true,TextAnchor.MiddleLeft);
        Blit(dash,580,y+20,247,8,new Color(.24f,.36f,.38f));
        if(f>0)Blit(dash,580,y+20,247*f,8,on?amber:paper);
        Blit(marker,572+236*f,y+11,26,26,on?Color.white:mist);
        TextAt(Mathf.RoundToInt(f*100).ToString(),828,y,70,48,19,mist,true);
    }
    bool Setting(string name,string value,float y){
        var rect=new Rect(378,y,524,46);
        bool on=Focusable(rect,ordinal++);
        TextAt(name,387,y,240,46,20,on?amber:paper,true,TextAnchor.MiddleLeft);
        TextAt(value,640,y,186,46,20,on?amber:paper,true);
        TextAt("‹",587,y-2,30,46,26,on?amber:mist,true);
        TextAt("›",848,y-2,30,46,26,on?amber:mist,true);
        var e=Event.current;
        bool click=e.type==EventType.MouseUp&&e.button==0&&rect.Contains(e.mousePosition);
        if(listOpen||!(click||on&&accept&&e.type==EventType.Repaint))return false;
        if(click)e.Use();
        accept=false;Sfx(1);return true;
    }
    void SelectResolution(int row){
        listOpen=false;accept=false;pick=ResolutionRow;
        SetDisplay(widths[row],Screen.fullScreen);
        Sfx(1);
    }
    void ResolutionPicker(){
        var e=Event.current;
        var field=new Rect(574,487,319,46);
        var control=new Rect(378,field.y,524,field.height);
        bool focused=Focusable(control,ordinal++);
        var tint=focused?amber:paper;
        TextAt(T("Çözünürlük","Resolution"),387,field.y,240,46,20,tint,true,TextAnchor.MiddleLeft);
        Panel(field.x,field.y,field.width,field.height,new Color(.09f,.21f,.23f));
        TextAt(Screen.width+" × "+Screen.height,640,field.y,186,46,20,tint,true);
        for(int i=0;i<4;i++)Panel(855+i*2,field.y+19+(listOpen?i:3-i)*2,16-i*4,2,tint);
        bool click=e.type==EventType.MouseUp&&e.button==0;
        if(!listOpen){
            if((click&&control.Contains(e.mousePosition))||
               (focused&&accept&&e.type==EventType.Repaint)){
                if(click)e.Use();
                pick=ResolutionRow;accept=false;listOpen=true;Tick();
                highlighted=Mathf.Max(0,System.Array.IndexOf(widths,Screen.width));
            }
            return;
        }
        const int step=44;
        int height=step*widths.Length+8;
        var popup=new Rect(field.x,field.y-height-2,field.width,height);
        Panel(popup.x,popup.y,popup.width,popup.height,ocean);
        for(int i=0;i<widths.Length;i++){
            var row=new Rect(popup.x+4,popup.y+4+i*step,popup.width-8,step);
            bool over=row.Contains(e.mousePosition);
            if(over&&(e.mousePosition-pointer).sqrMagnitude>.2f&&highlighted!=i){highlighted=i;Tick();}
            if(highlighted==i)Panel(row.x,row.y,row.width,step,new Color(.12f,.26f,.27f));
            TextAt(Dimensions(widths[i]),640,row.y,186,step,19,highlighted==i?amber:paper,true);
            if(Screen.width==widths[i])Blit(check,851,row.y+10,24,24,Color.white);
            if(click&&over){e.Use();SelectResolution(i);return;}
        }
        if(click&&!popup.Contains(e.mousePosition)){
            listOpen=false;Tick();e.Use();
        }
    }
    void OnGUI(){
        if(!veil)SetupInterface();
        if(label==null)label=new GUIStyle(GUI.skin.label){wordWrap=true,padding=new RectOffset()};
        scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        padX=(Screen.width/scale-1280)/2;padY=(Screen.height/scale-720)/2;
        GUI.matrix=Matrix4x4.TRS(new Vector3(padX*scale,padY*scale,0),Quaternion.identity,Vector3.one*scale);
        alpha=1;ordinal=0;

        if(running){Hud();return;}
        Menu();
        if(Event.current.type==EventType.Repaint){pointer=Event.current.mousePosition;accept=false;}
    }
    void Menu(){
        if(screen=="menu"){
            Blit(veil,-padX,-padY,1280+padX*2,720+padY*2,Color.white);
            Icon(0,634,90,646,168);
            bool save=Get("save")==1;
            if(!save&&Time.unscaledTime<resetNoticeUntil)
                TextAt(T("Kayıt verileri sıfırlandı.","Save data reset."),711,260,460,32,18,mist,true);
            float y=save?274:296;
            if(save){
                if(Choice(T("Devam Et","Continue"),y,941))Load(Get("level"),"resume");
                int stone=Get("cp");
                string progress=stone>0?T("   ·   Kontrol noktası ","   ·   Checkpoint ")+stone:"";
                TextAt(Titles[Mathf.Clamp(Get("level"),0,2)]+progress,721,y+42,440,28,16,mist);
                y+=79;
            }
            if(Choice(T("Yeni Oyun","New Game"),y,941))RequestStart(0);
            if(Choice(T("Bölümler","Chapters"),y+54,941))Show("levels");
            if(Choice(T("Ayarlar","Settings"),y+108,941)){previous="menu";Show("settings");}
            if(Choice(T("Emeği Geçenler","Credits"),y+162,941))Show("credits");
            if(Choice(T("Çıkış","Quit"),y+216,941))Application.Quit();
            if(Choice(tr?"Türkçe":"English",637,941,true,18,220)){tr=!tr;SaveOptions();}
            return;
        }
        Panel(-padX,-padY,1280+padX*2,720+padY*2,new Color(.018f,.088f,.12f,.89f));
        switch(screen){
            case "intro":
                Icon(5,605,95,70,70);
                Line(Titles[chapter],211,39,true);
                string[] story=tr?new[]{"Ormanın ışığı söndü. Üç tohum kayıp.\nPip, fenerinle ilk tohumu bul.","Kayıp şehrin taşları ışığı hatırlıyor.\nİkinci tohumu kemerlerin ardında ara.","Son tohum kristallerin arasında uyuyor.\nOrmanı yeniden uyandır."}:new[]{"The forest has gone dark. Three seeds are missing.\nPip, take your lantern and find the first seed.","The stones of a lost city remember light.\nLook beyond the arches for the second seed.","The last seed sleeps among crystals.\nBring the forest back to life."};
                TextAt(story[chapter],280,282,720,109,24,paper);
                if(Choice(T("Yola Çık","Set Out"),482))Show("");
                break;
            case "confirm":
                Line(pendingChapter<0?T("Baştan başlansın mı?","Start over?"):Titles[pendingChapter],188,34,true);
                Line(T("Son kontrol noktanın üzerine kaydedilecek.","This will replace your current checkpoint."),269,20);
                if(Choice(T("Geri","Back"),364))Back();
                if(Choice(pendingChapter<0?T("Baştan Başla","Start Over"):T("Bölümü Başlat","Start Chapter"),432))
                    Load(Mathf.Max(0,pendingChapter),"new");
                break;
            case "pause":
                Heading(Titles[chapter]);
                if(Choice(T("Devam Et","Resume"),192))Show("");
                if(Choice(T("Kontrol Noktasına Dön","Return to Checkpoint"),253)){Show("");ReturnToStone(true);}
                if(Choice(T("Ayarlar","Settings"),314)){previous="pause";Show("settings");}
                if(Choice(T("Ana Menü","Main Menu"),375)){Save();Load(0,"menu");}
                Legend("AD",T("Hareket","Move"),292,521);
                Legend("SPACE",T("Zıpla","Jump"),552,521);
                Legend("F",T("Fener","Lantern"),835,521);
                Legend("E",T("Etkileşim","Interact"),292,583);
                Legend("R",T("Yeniden dene","Retry"),552,583);
                Legend("ESC",T("Devam et","Resume"),835,583);
                break;
            case "settings":
                Heading(T("Ayarlar","Settings"));
                if(Setting(T("Dil","Language"),tr?"Türkçe":"English",184))tr=!tr;
                Slider(T("Ana ses","Master"),ref master,249);Slider(T("Müzik","Music"),ref volume,302);Slider(T("Efektler","Effects"),ref effects,355);
                if(Setting(T("Ekran modu","Display mode"),Screen.fullScreen?T("Tam ekran","Full screen"):T("Pencere","Windowed"),430))
                    SetDisplay(Screen.width,!Screen.fullScreen);
                ResolutionPicker();
                if(Choice(T("Kaydet ve Dön","Save & Back"),565))Back();
                if(Choice(T("Kayıt Verilerini Sıfırla","Reset Save Data"),630,size:19,w:320,warningAction:true))
                    Show("reset");
                break;
            case "reset":
                Line(T("Kayıt verileri sıfırlansın mı?","Reset save data?"),155,34,true);
                Line(T("Kontrol noktan, açtığın bölümler ve yaprak rekorların silinecek.",
                       "Your checkpoint, unlocked chapters and leaf records will be deleted."),235,21);
                Line(T("Dil, ses ve ekran ayarların korunacak.",
                       "Language, audio and display settings will stay the same."),274,19);
                TextAt(T("Bu işlem geri alınamaz.","This cannot be undone."),220,326,840,39,19,coral,true);
                if(Choice(T("Vazgeç","Cancel"),403))Back();
                if(Choice(T("Evet, Sıfırla","Yes, Reset"),469,warningAction:true))ResetProgress();
                break;
            case "levels":
                Heading(T("Bölümler","Chapters"));
                for(int i=0;i<3;i++){
                    bool ok=Get("open")>=i;
                    if(Choice(ok?Titles[i]:T("Kilitli","Locked"),213+i*83,640,ok))RequestStart(i);
                    if(Get("open")>i){Icon(1,847,224+i*83,25,25);TextAt(Get("best"+i).ToString(),878,218+i*83,44,37,18,mist);}
                }
                if(Get("save")==1)Line(T("Bölümü başlatırsan mevcut kayıt noktan değişir.","Starting a chapter replaces the current checkpoint."),476,17);
                if(Choice(T("Geri","Back"),563))Back();break;
            case "credits":
                Icon(0,369,75,566,147);
                Line("OguzzTok",280,31,true);
                Line(T("Kod ve çizimler OpenAI Codex yardımıyla hazırlandı.","Code and artwork created with OpenAI Codex."),369,19);
                Line(T("Müzik ve ses efektleri OpenAI Sound ile üretildi.","Music and sound effects generated with OpenAI Sound."),409,19);
                if(Choice(T("Geri","Back"),543))Back();break;
            case "end":
                Line(chapter==2?T("Orman yeniden uyandı","The forest awakens"):T("Tohum bulundu","Seed recovered"),124,37,true);
                for(int i=0;i<=chapter;i++)Icon(5,606-chapter*47+i*94,239,68,68);
                Line(T("Altın yapraklar     ","Golden leaves     ")+leaves.Count+" / "+total,351);
                Line(T("Süre     ","Time     ")+((int)seconds/60)+":"+((int)seconds%60).ToString("00")+T("       Yeniden doğuş     ","       Respawns     ")+lost,404,18);
                if(Choice(chapter==2?T("Ana Menü","Main Menu"):T("Sonraki Bölüm","Next Chapter"),530))Load((chapter+1)%3,chapter==2?"menu":"new");break;
        }
    }
    void Legend(string key,string action,float x,float y){
        Key(key,x,y);
        TextAt(action,x+KeyWidth(key)+13,y-3,176,40,18,paper,false,TextAnchor.MiddleLeft);
    }
}
