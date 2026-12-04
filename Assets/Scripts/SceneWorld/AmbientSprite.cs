using UnityEngine;

namespace PocketWilds
{
    public class AmbientSprite : MonoBehaviour
    {
        public SpriteRenderer target;
        public Sprite[] frames;
        public float secondsPerFrame = 1;
        public float phase;
        int previous=-1;
        void Update()
        {
            if(frames==null||frames.Length==0||target==null)return;
            int frame=(int)((Time.time+phase)/Mathf.Max(.05f,secondsPerFrame))%frames.Length;
            if(frame!=previous){target.sprite=frames[frame];previous=frame;}
        }
    }
}
