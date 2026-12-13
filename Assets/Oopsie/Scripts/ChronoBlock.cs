using UnityEngine;

namespace OopsieClocksie
{
    public enum BlockReward { Coin, BorrowedTime, RewindTrap }
    public sealed class ChronoBlock : MonoBehaviour
    {
        public BlockReward reward;
        public bool breakable;
        public Sprite usedSprite, coinSprite;
        public bool Used { get; private set; }
        ClocksieGame game;
        BoxCollider2D box;
        SpriteRenderer visual, pop;
        Sprite original;
        float bump=-1;
        void Awake()
        {
            game=FindFirstObjectByType<ClocksieGame>();box=GetComponent<BoxCollider2D>();var source=GetComponent<SpriteRenderer>();original=source.sprite;
            var go=new GameObject("Block bump art");go.transform.SetParent(transform,false);visual=go.AddComponent<SpriteRenderer>();
            visual.sprite=original;visual.sharedMaterial=source.sharedMaterial;visual.sortingOrder=source.sortingOrder;source.enabled=false;
            var coin=new GameObject("Clock token pop");coin.transform.SetParent(transform,false);pop=coin.AddComponent<SpriteRenderer>();
            pop.sprite=coinSprite;pop.sharedMaterial=source.sharedMaterial;pop.sortingOrder=12;pop.enabled=false;
        }
        void OnCollisionEnter2D(Collision2D collision)
        {
            var player=collision.gameObject.GetComponent<ClocklingController>();
            if(Used||player==null||game.State!=RunState.Running||player.Body.position.y>box.bounds.min.y-.2f)return;
            for(int i=0;i<collision.contactCount;i++)if(collision.GetContact(i).point.y<=box.bounds.min.y+.12f){Hit();return;}
        }
        void Hit()
        {
            Used=true;bump=0;visual.sprite=usedSprite!=null?usedSprite:original;visual.enabled=!breakable;box.enabled=!breakable;
            pop.enabled=true;pop.color=reward==BlockReward.BorrowedTime?PixelArt.Mint:reward==BlockReward.RewindTrap?PixelArt.Hex("c09ad9"):PixelArt.Gold;
            game.GiveBlockReward(reward,transform.position);
            game.BlockBumped(transform.position);
            if(breakable)game.Burst(transform.position,PixelArt.Gold,10);
        }
        void Update()
        {
            if(bump<0||game.State==RunState.Paused)return;
            bump+=Time.deltaTime;visual.transform.localPosition=Vector3.up*(Mathf.Sin(Mathf.Clamp01(bump/.2f)*Mathf.PI)*.2f);
            pop.transform.localPosition=Vector3.up*(.7f+Mathf.Sin(Mathf.Clamp01(bump/.65f)*Mathf.PI*.5f)*1.2f);
            var tint=pop.color;tint.a=1-Mathf.InverseLerp(.35f,.7f,bump);pop.color=tint;
            if(bump>.7f){bump=-1;pop.enabled=false;}
        }
        public void ResetBlock(){Used=false;box.enabled=true;visual.enabled=true;visual.sprite=original;visual.transform.localPosition=Vector3.zero;pop.enabled=false;bump=-1;}
    }
}
