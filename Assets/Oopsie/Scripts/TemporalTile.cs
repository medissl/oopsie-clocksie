using UnityEngine;

namespace OopsieClocksie
{
    public sealed class TemporalTile : MonoBehaviour
    {
        public float Age { get; private set; }=-1;
        ClocksieGame game;
        Vector3 start;
        SpriteRenderer[] art;
        void Awake(){game=FindFirstObjectByType<ClocksieGame>();start=transform.position;art=GetComponentsInChildren<SpriteRenderer>();}
        void Update()
        {
            if(game.State!=RunState.Running&&game.State!=RunState.Dead)return;
            if(Age<0){
                if(game.State==RunState.Running&&game.player.Grounded&&Mathf.Abs(game.player.Body.position.x-start.x)<.94f&&Mathf.Abs(game.player.Body.position.y-.84f-start.y)<.18f)Age=0;
                else return;
            }
            Age+=Time.deltaTime;
            float fall=Age<.28f?0:Age<.56f?Mathf.SmoothStep(0,1,(Age-.28f)/.28f):Age<1.45f?1:1-Mathf.SmoothStep(0,1,(Age-1.45f)/.35f);
            transform.position=start+Vector3.down*(fall*4.1f);
            foreach(var sprite in art)sprite.color=Age<.28f?Color.Lerp(Color.white,PixelArt.Red,Age/.28f):Age>1.45f?PixelArt.Mint:PixelArt.Hex("9a86ab");
            if(Age>=1.8f)ResetTile();
        }
        public void ResetTile(){Age=-1;transform.position=start;foreach(var sprite in art)sprite.color=Color.white;}
    }
}
