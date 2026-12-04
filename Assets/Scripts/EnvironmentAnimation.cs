using UnityEngine;

namespace PocketWilds
{
    // Discrete frames keep the animation on the same pixel grid as the world.
    public static class EnvironmentAnimation
    {
        public const float RustleDuration = .8f;
        public static int WindFrame(float time,int x,int y) => Mathf.FloorToInt(time*1f+x*.17f+y*.11f)&3;
        public static int WaterFrame(float time,int x,int y) => Mathf.FloorToInt(time*1.5f+x*.13f+y*.21f)&3;
        public static int GrassFrame(float time,int x,int y,float disturbedAt)
        {
            float age=time-disturbedAt;
            return age>=0&&age<RustleDuration ? 4+Mathf.Min(3,(int)(age/(RustleDuration/4))) : WindFrame(time,x,y);
        }
    }
}
