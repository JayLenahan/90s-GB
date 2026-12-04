using UnityEngine;

namespace PocketWilds
{
    public class PixelFollowCamera : MonoBehaviour
    {
        public Transform target;
        public AreaScene area;
        public Camera view;
        void LateUpdate()
        {
            if(target==null||area==null)return;
            // Direct follow avoids a second easing layer fighting the grid movement.
            float x=Mathf.Clamp(target.position.x,5,Mathf.Max(5,area.size.x-5));
            float y=Mathf.Clamp(target.position.y+.5f,-Mathf.Max(4.5f,area.size.y-4.5f),-4.5f);
            transform.position=new Vector3(Mathf.Round(x*16)/16,Mathf.Round(y*16)/16,-10);
            float scale=Mathf.Max(1,Mathf.Floor(Mathf.Min(Screen.width/160f,Screen.height/144f)));
            float w=160*scale,h=144*scale;
            if(Screen.width<160||Screen.height<144){float fit=Mathf.Min(Screen.width/160f,Screen.height/144f);w=160*fit;h=144*fit;}
            view.aspect=160f/144f;
            view.pixelRect=new Rect((Screen.width-w)/2,(Screen.height-h)/2,w,h);
        }
    }
}
