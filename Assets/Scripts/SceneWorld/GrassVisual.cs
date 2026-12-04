using UnityEngine;

namespace PocketWilds
{
    public class GrassVisual : MonoBehaviour
    {
        public SpriteRenderer back, front;
        public Sprite[] fullFrames, frontFrames;
        public float phase;
        float disturbed=-100;
        int previous=-1;
        public void React() {disturbed=Time.time;}
        void Update()
        {
            float age=Time.time-disturbed;
            int index=age<.8f?4+Mathf.Min(3,(int)(age/.2f)):(int)(Time.time+phase)%4;
            if(index==previous)return;
            back.sprite=fullFrames[index];front.sprite=frontFrames[index];previous=index;
        }
    }
}
