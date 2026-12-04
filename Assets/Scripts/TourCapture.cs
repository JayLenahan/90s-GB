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
            string[] areas={"mossbank","orchard","alderwick","pinewatch","flintvale","riverwalk","bellwater","mossbank-5-11"};
            int[] x={19,17,19,21,23,18,21,7}, y={18,17,18,17,16,10,17,9};
            for(int i=0;i<areas.Length;i++)
            {
                mode="world";Travel(areas[i],x[i],y[i]);
                yield return new WaitForSeconds(.4f);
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
