using UnityEngine;

namespace OopsieClocksie
{
    public sealed class SkyBird : MonoBehaviour
    {
        public Sprite[] frames;
        public float left,right,height=11,speed=3,phase;
        public bool rightward=true;
        SpriteRenderer art;
        void Awake(){art=GetComponent<SpriteRenderer>();art.flipX=!rightward;}
        void Update()
        {
            float span=Mathf.Max(1,right-left),t=Mathf.Repeat(Time.time*speed/span+phase,1);
            float x=Mathf.Lerp(left,right,rightward?t:1-t),y=height+Mathf.Sin(Time.time*1.4f+phase*8)*.15f;
            transform.position=new Vector3(Mathf.Round(x*16)/16,Mathf.Round(y*16)/16,0);
            if(frames.Length==3){int beat=(int)(Time.time*7+phase*6)%6;art.sprite=frames[beat==0?1:beat==2?2:0];}
        }
    }
}
