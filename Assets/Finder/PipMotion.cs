using UnityEngine;

public class PipMotion : MonoBehaviour
{
    public Sprite[] frames;
    Rigidbody2D body;
    SpriteRenderer face;
    public bool grounded {get;private set;}
    public float direction {get;private set;}=1;
    public float walk, jumpBuffer, grace, hurt;
    public bool held, lamp;
    float step;
    public FinderGame game;
    public void ResetAt(Vector2 pos) {
        body=GetComponent<Rigidbody2D>(); face=GetComponent<SpriteRenderer>();
        body.position=pos;transform.position=pos;
        body.linearVelocity=Vector2.zero;
        walk=grace=jumpBuffer=hurt=0; direction=1;face.flipX=false;face.color=Color.white;
    }

    void FixedUpdate() {
        if(!game || !game.running) return;
        float dt=Time.fixedDeltaTime;
        var v=body.linearVelocity;
        bool was=grounded;
        grounded=v.y<=.2f && Physics2D.BoxCast(body.position+Vector2.down*.815f,new Vector2(.55f,.08f),0,Vector2.down,.159f,1<<6);
        if(grounded && !was) game.Dust();
        grace=grounded?.108f:grace-dt;
        jumpBuffer-=dt; hurt-=dt;
        if(walk!=0) direction=Mathf.Sign(walk);
        v.x=Mathf.MoveTowards(v.x,walk*6.9f,dt*(grounded?68:44));
        if(jumpBuffer>0 && grace>0){
            v.y=12.6f;grace=jumpBuffer=0;grounded=false;
            game.Sfx(0);game.Dust();
        }
        if(!held && v.y>5.8f) v.y=5.8f;
        body.gravityScale=v.y<0?3.9f:3;
        body.linearVelocity=v;
        float before=step;
        if(grounded) step+=Mathf.Abs(v.x)*dt*2.4f;
        if((int)(before/4)!=(int)(step/4))game.Sfx(6);
        int frame=!grounded?(v.y>0?10:11):Mathf.Abs(v.x)>.3f?(int)step%8:lamp?13:Time.time%3<.14f?9:8;
        face.sprite=frames[hurt>.81f?12:frame];
        face.flipX=direction<0;
        face.color=hurt>1.15f?new Color(1,.54f,.42f):hurt>0?new Color(1,.93f,.81f,.72f):Color.white;
    }
}
