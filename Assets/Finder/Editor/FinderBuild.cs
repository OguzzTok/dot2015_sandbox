using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Tilemaps;
using UnityEngine.Rendering.Universal;
using UnityEditor.Build.Reporting;
using Object=UnityEngine.Object;

public static class FinderBuild {
    const string Root="Assets/Finder/";
    static string[] names={"01 Woods","02 Ruins","03 Depths"};
    static string[] layouts={"JLBCSL","KMTLDAV","LTCSVMBX"};
    static string[] levels=>names.Select(n=>Root+n+".unity").ToArray();
    static Dictionary<string,GameObject> prefabs=new();
    static Dictionary<string,Sprite> art=new();
    static int id,chapter,group;
    static Transform objects,decor;
    static Tilemap map;
    static PhysicsMaterial2D smooth;
    static Material lit;
    static T Asset<T>(string file) where T:Object=>AssetDatabase.LoadAssetAtPath<T>(Root+file);
    static void Write(Object obj,string path) {
        if(Asset<Object>(path)!=null) AssetDatabase.DeleteAsset(Root+path);
        AssetDatabase.CreateAsset(obj,Root+path);
    }

    [MenuItem("The Finder/Open The Finder %#F8")]
    public static void OpenGame(){
        if(EditorApplication.isPlayingOrWillChangePlaymode || !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;
        EditorBuildSettings.scenes=levels.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
        EditorSceneManager.OpenScene(levels[0]);
        if(SceneView.lastActiveSceneView!=null)
            SceneView.lastActiveSceneView.Frame(new Bounds(new Vector3(10,2,0),new Vector3(18,10,0)),true);
    }
    [MenuItem("The Finder/Tools/Recreate authored levels")]
    public static void ConfirmPrepare(){
        if(EditorUtility.DisplayDialog("The Finder","Replace the three Finder scenes, tiles and prefabs with their generated versions?", "Regenerate","Cancel"))Prepare();
    }
    public static void Prepare(){
        Directory.CreateDirectory(Root+"Prefabs");
        Directory.CreateDirectory(Root+"Tiles");
        AssetDatabase.Refresh();
        AssetDatabase.StartAssetEditing();
        try{
            foreach(var path in Directory.GetFiles(Root+"Art","*.png")){
                var t=(TextureImporter)AssetImporter.GetAtPath(path.Replace('\\','/'));
                if(t.textureType==TextureImporterType.Sprite && t.spritePixelsPerUnit==96 && t.spriteImportMode==SpriteImportMode.Single)continue;
                t.textureType=TextureImporterType.Sprite;t.spriteImportMode=SpriteImportMode.Single;
                var settings=new TextureImporterSettings();
                t.ReadTextureSettings(settings);settings.spriteMeshType=SpriteMeshType.FullRect;
                t.SetTextureSettings(settings);
                t.spritePixelsPerUnit=96;t.mipmapEnabled=false;t.alphaIsTransparency=true;
                t.textureCompression=TextureImporterCompression.Uncompressed;
                t.SaveAndReimport();
            }
        } finally{AssetDatabase.StopAssetEditing();}
        foreach(var path in Directory.GetFiles(Root+"Art","*.png")){
            var key=Path.GetFileNameWithoutExtension(path);
            art[key]=Asset<Sprite>("Art/"+key+".png");
            if(!art[key])throw new Exception("Sprite missing "+key);
        }
        lit=AssetDatabase.LoadAssetAtPath<Material>("Packages/com.unity.render-pipelines.universal/Runtime/Materials/Sprite-Lit-Default.mat");
        smooth=new PhysicsMaterial2D("Glide"){friction=0,bounciness=0};Write(smooth,"Glide.physicsMaterial2D");
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        Prefab("Pip",2.66f,2,0,true);
        Prefab("Leaf",.6f,.6f);Prefab("Key",.98f,.65f);Prefab("Beam",2.72f,.37f,1);
        Prefab("Boat",3.3f,.55f,1);Prefab("Thorn",2,.84f);Prefab("Shade",1.23f,1);
        Prefab("Door",3.6f,4.5f);Prefab("Gate",1,4.8f,1);Prefab("Box",1.26f,1.26f,2);
        Prefab("Mirror",1.12f,1.66f);Prefab("Plate",1.78f,.32f);
        Prefab("Beacon",1.18f,1.89f);Prefab("Seed",1,1);
        for(chapter=0;chapter<3;chapter++)MakeLevel();
        EditorBuildSettings.scenes=levels.Select(p=>new EditorBuildSettingsScene(p,true)).ToArray();
        AssetDatabase.SaveAssets();
        EditorSceneManager.OpenScene(levels[0]);
    }
    static SpriteRenderer Render(string key,float w,float h,int order,Transform parent=null,bool lights=false){
        var o=new GameObject(key);o.transform.SetParent(parent);
        var s=o.AddComponent<SpriteRenderer>();s.sprite=art[key];s.sortingOrder=order;
        if(lights)s.sharedMaterial=lit;
        var b=s.sprite.bounds.size;
        o.transform.localScale=new Vector3(w/b.x,h/b.y,1);
        return s;
    }
    static void Prefab(string key,float w,float h,int solid=0,bool player=false){
        var s=Render(player?"Pip8":key,w,h,player?20:key=="Door"?-4:4,null,player||key=="Box"||key=="Gate"||key=="Door");
        GameObject o=s.gameObject;o.name=key;
        if(player||solid>0){
            var col=o.AddComponent<BoxCollider2D>();col.sharedMaterial=smooth;
            col.size=player?new Vector2(.62f,1.39f): (Vector2)s.sprite.bounds.size;
            if(player)col.offset=Vector2.down*.24f;else o.layer=6;
            if(solid==2||player||key=="Boat"){
                var rb=o.AddComponent<Rigidbody2D>();
                rb.freezeRotation=true;rb.collisionDetectionMode=CollisionDetectionMode2D.Continuous;
                rb.interpolation=RigidbodyInterpolation2D.Interpolate;
                if(key=="Boat")rb.bodyType=RigidbodyType2D.Kinematic;
                if(key=="Box"){rb.mass=.26f;rb.linearDamping=5;rb.gravityScale=3;}
            }
        }
        if(player)o.AddComponent<PipMotion>().frames=Enumerable.Range(0,14).Select(i=>art["Pip"+i]).ToArray();
        else o.AddComponent<Relic>().kind=key;
        prefabs[key]=PrefabUtility.SaveAsPrefabAsset(o,Root+"Prefabs/"+key+".prefab");Object.DestroyImmediate(o);
    }
    static Relic Add(string key,float x,float y){
        var o=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[key],objects);
        var r=o.GetComponent<Relic>();r.id=id++;r.group=group;r.home=new Vector2(x,y);
        o.transform.position=r.home;o.name=key+" "+group+"."+r.id;
        PrefabUtility.RecordPrefabInstancePropertyModifications(r);PrefabUtility.RecordPrefabInstancePropertyModifications(o.transform);
        return r;
    }
    static void Art(string name,float x,float y,float w,float height,int order,Transform p){
        Render(name,w,height,order,p).transform.position=new Vector3(x,y,0);
    }
    static Tile TileFor(string key){
        var tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=art[key];tile.colliderType=Tile.ColliderType.Grid;
        Write(tile,"Tiles/"+key+".asset");return tile;
    }
    static void MakeLevel(){
        id=0;var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var game=new GameObject("The Finder").AddComponent<FinderGame>();game.chapter=chapter;
        game.layout=layouts[chapter];int length=game.layout.Length*30;
        game.music=Asset<AudioClip>("Audio/Track"+chapter+".wav");
        game.icons=new[]{"Title","Leaf","Heart","Dot","Orb","Seed"}.Select(n=>art[n]).ToArray();
        game.view=new GameObject("Main Camera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        game.view.orthographic=true;game.view.orthographicSize=5.625f;game.view.tag="MainCamera";game.view.transform.position=new Vector3(10,2.2f,-10);
        var sun=new GameObject("Canopy light").AddComponent<Light2D>();sun.lightType=Light2D.LightType.Global;
        sun.intensity=new[]{1f,.91f,.63f}[chapter];game.sun=sun;
        var p=(GameObject)PrefabUtility.InstantiatePrefab(prefabs["Pip"]);
        p.transform.position=new Vector3(4,.95f,0);
        game.pip=p.GetComponent<PipMotion>();game.pip.game=game;
        PrefabUtility.RecordPrefabInstancePropertyModifications(game.pip);PrefabUtility.RecordPrefabInstancePropertyModifications(p.transform);
        game.lantern=new GameObject("Lantern").AddComponent<Light2D>();game.lantern.lightType=Light2D.LightType.Point;
        game.lantern.pointLightOuterRadius=4;game.lantern.color=new Color(1,.68f,.25f);
        game.lantern.transform.position=new Vector3(4.6f,1,0);
        var grid=new GameObject("Grid",typeof(Grid));
        map=new GameObject("Terrain "+length+" tiles",typeof(Tilemap),typeof(TilemapRenderer)).GetComponent<Tilemap>();
        map.transform.SetParent(grid.transform);map.gameObject.layer=6;map.GetComponent<TilemapRenderer>().sharedMaterial=lit;
        var soil=TileFor("Earth"+chapter);
        var turf=Enumerable.Range(0,4).Select(i=>TileFor("Grass"+chapter+i)).ToArray();
        decor=new GameObject("Understory").transform;
        var bg=new GameObject("Parallax").transform;
        Art("Sky"+chapter,10,2.2f,24,13.5f,-60,bg);
        for(int i=0;i<2;i++)for(int j=-1;j<=1;j++)Art((i==0?"Vale":"Bough")+chapter,10+j*24,2.2f,24.02f,15,-55+i*5,bg);
        game.layers=bg;
        UnityEngine.Random.InitState(120+chapter);
        for(group=0;group<game.layout.Length;group++){
            int a=group*30;char type=game.layout[group];
            objects=new GameObject((group+1)+" • "+type).transform;
            if(group>0)Add("Beacon",a+2,.945f);
            for(int i=0;i<30;i++){
                int x=a+i;
                if((type=='L'||type=='V'||type=='X')&&i>=8&&i<22 ||type=='T'&&i>=10&&i<20||type=='J'&&(i>=9&&i<=11||i>=19&&i<=21))continue;
                int top=type=='J'&&i>=12&&i<=18?1:0;
                if(type=='S'&&i>=12&&i<=16)top=1;
                for(int y=-7;y<top;y++)map.SetTile(new Vector3Int(x,y,0),y==top-1?turf[x%4]:soil);
                if(i%4==0 || UnityEngine.Random.value<.16f){
                    float h=UnityEngine.Random.Range(.35f,1.1f);
                    if(chapter==2)Art("Gem2",x+.33f,top+h*.63f,h*1.6f,h*1.5f,-7,decor);
                    else Art("Fern",x+.42f,top+h*.45f,h*1.9f,h,-7,decor);
                    Art("Vine",x+.5f,top-h-.09f,h*1.6f,h*2,2,decor);
                }
            }
            void L(float x,float y)=>Add("Leaf",a+x,y);
            void Step(int x,int y,int count){for(int z=0;z<count;z++)map.SetTile(new Vector3Int(a+x+z,y-1,0),turf[z%4]);}
            void Gate(int x)=>Add("Gate",a+x,2.4f);
            switch(type){
                case 'J': L(7,1);L(10.5f,2.9f);L(15,2);L(20.5f,2.8f);break;
                case 'L':case 'V':case 'X':
                    for(int i=0;i<3;i++){
                        float y=type=='V'?2.45f-i*.73f:.42f+(.66f*i);
                        Add("Beam",a+10.65f+i*4.35f,y);L(10.65f+i*4.35f,y+1.12f);
                    }
                    if(type=='X'){Add("Mirror",a+5,.83f);Gate(24);}
                    if(type=='V')Step(5,1,3);
                    break;
                case 'T':Add("Boat",a+15,.54f);L(12,2);L(15,2);L(18,2);break;
                case 'B':Add("Box",a+8,.65f);Add("Plate",a+14,.16f);Gate(20);L(12,2.7f);L(17,1);break;
                case 'C':Add("Beacon",a+8,.945f);Gate(19);Add("Thorn",a+14,.42f);L(14,2.6f);break;
                case 'S':Add("Shade",a+8,.5f);Add("Thorn",a+14,1.42f);Add("Shade",a+22,.5f);L(8,2.5f);L(14,3.4f);L(22,2.4f);break;
                case 'K':Step(6,2,4);Step(11,4,4);Add("Key",a+13,4.8f);Gate(20);L(8,3);Add("Thorn",a+17,.42f);break;
                case 'M':Add("Mirror",a+8,.83f);Add("Mirror",a+16,.83f);Gate(22);L(12,2.7f);Add("Thorn",a+12,.42f);break;
                case 'D':Step(6,2,4);Step(12,2,4);Add("Plate",a+8,2.16f);Add("Plate",a+14,2.16f);Gate(21);L(11,3.8f);break;
                case 'A':Add("Box",a+7,.65f);Add("Plate",a+12,.16f);Add("Mirror",a+17,.83f);Gate(22);L(14,1);break;
            }
            if(group==game.layout.Length-1){Add("Seed",a+26,.98f);Add("Door",a+28,2.25f);}
            else {L(group%2==1?28.5f:26,1.1f);if(group%2==1){Step(24,2,3);L(25,3.2f);}}
        }
        var rb=map.gameObject.AddComponent<Rigidbody2D>();rb.bodyType=RigidbodyType2D.Static;
        var composite=map.gameObject.AddComponent<CompositeCollider2D>();composite.sharedMaterial=smooth;
        var col=map.gameObject.AddComponent<TilemapCollider2D>();col.compositeOperation=Collider2D.CompositeOperation.Merge;col.extrusionFactor=.01f;
        map.CompressBounds();game.map=map;
        EditorSceneManager.SaveScene(scene,levels[chapter]);
        Debug.Log("AUTHORED "+length+" tiles and "+id+" objects");
    }

    public static void All(){Prepare();Build();}
    public static void Build(){
        PlayerSettings.productName="The Finder";PlayerSettings.companyName="OguzzTok";
        PlayerSettings.SetApplicationIdentifier(UnityEditor.Build.NamedBuildTarget.Standalone,"com.oguzztok.thefinder");
        PlayerSettings.bundleVersion="1.0.1";
        PlayerSettings.fullScreenMode=FullScreenMode.FullScreenWindow;
        PlayerSettings.defaultIsNativeResolution=false;
        PlayerSettings.defaultScreenWidth=1920;PlayerSettings.defaultScreenHeight=1080;
        var portrait=Asset<Texture2D>("Art/PipIcon.png");
        if(!portrait)throw new Exception("Missing Pip icon");
        PlayerSettings.SetIcons(UnityEditor.Build.NamedBuildTarget.Unknown,new[]{portrait},IconKind.Any);
        AssetDatabase.SaveAssets();
        PlayerSettings.runInBackground=false;
        var result=BuildPipeline.BuildPlayer(levels,"../Win/The Finder.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(result.summary.result!=BuildResult.Succeeded)throw new Exception("Build failed "+result.summary.result);
    }
}
