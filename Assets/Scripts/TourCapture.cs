#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace PocketWilds
{
    public partial class PocketGame
    {
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            int option=Array.IndexOf(args,"--capture-tour");
            if(option<0||option+1>=args.Length)yield break;
            string folder=args[option+1];Directory.CreateDirectory(folder);
            string[] areas={"mossbank","orchard","alderwick","pinewatch","flintvale","riverwalk","bellwater","mossbank-10-4"};
            int[] x={12,15,12,16,15,16,15,4}, y={9,17,14,17,10,7,11,7};
            for(int i=0;i<areas.Length;i++)
            {
                mode="world";Travel(areas[i],x[i],y[i]);
                yield return new WaitForSeconds(2f);
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,areas[i]+".png"));
                yield return new WaitForSeconds(.3f);
            }
            mode="region";yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,"region-map.png"));
            yield return new WaitForSeconds(.5f);
            Debug.Log("TOUR_CAPTURE_OK");Application.Quit();
        }
    }
}
#endif
