using UnityEngine;

namespace OopsieClocksie
{
    public sealed class ThroneDoor : MonoBehaviour
    {
        ClocksieGame game;
        SpriteRenderer art;
        float sparks;
        void Awake() { game=FindFirstObjectByType<ClocksieGame>();art=GetComponent<SpriteRenderer>(); }
        void Update()
        {
            if(game.LevelNumber>=ClockChapter.Count)return;
            art.color=Color.Lerp(Color.white,new Color(.65f,1,1),.5f+Mathf.Sin(game.AttemptTime*4)*.5f);
            if(game.State!=RunState.Running || Mathf.Abs(game.player.Body.position.x-transform.position.x)>16)return;
            sparks+=Time.deltaTime;
            if(sparks>.3f){sparks=0;game.Burst(transform.position+Vector3.up*.4f,PixelArt.Mint,1);}
        }
        void OnTriggerEnter2D(Collider2D other)
        { if (other.GetComponent<ClocklingController>() != null) game.ReachExit(); }
    }
}
