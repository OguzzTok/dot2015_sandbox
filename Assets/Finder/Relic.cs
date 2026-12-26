using UnityEngine;

// Scene objects use local group numbers so links remain editable in the Inspector.
public class Relic : MonoBehaviour
{
    public string kind;
    public int group, id;
    public Vector2 home;
    [System.NonSerialized] public float timer;
    [System.NonSerialized] public int state;
    [System.NonSerialized] public SpriteRenderer face;
    [System.NonSerialized] public BoxCollider2D box;
    [System.NonSerialized] public Rigidbody2D body;
    public void Setup() {
        face=GetComponent<SpriteRenderer>();
        box=GetComponent<BoxCollider2D>();
        body=GetComponent<Rigidbody2D>();
    }
}
