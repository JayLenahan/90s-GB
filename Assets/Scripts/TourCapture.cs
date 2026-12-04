#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.Collections;
using System.IO;
using UnityEngine;
namespace PocketWilds
{
    public partial class PocketGame
    {
        static void Require(bool condition,string message)
        {
            if(condition)return;
            Debug.LogError("WORLD_SMOKE_FAILED: "+message);Application.Quit(1);throw new Exception(message);
        }
        IEnumerator CaptureMotion(string folder)
        {
            Directory.CreateDirectory(folder);
            int doors=0;
            foreach(var area in Region.Areas.Values)
                foreach(var door in area.props)
                {
                    if(door.target==null)continue;
                    mode="world";Travel(area.id,door.DoorX-1,door.ApproachY);
                    Require(!TryStep(0,-1),"Walking into facade should not enter "+door.words);
                    Travel(area.id,door.DoorX,door.ApproachY);facing=1;
                    Require(TryStep(0,-1),"Door should accept aligned approach");
                    float deadline=Time.realtimeSinceStartup+8f;
                    while(mode=="transition" && Time.realtimeSinceStartup<deadline)yield return null;
                    Require(state.area==door.target && state.x==door.tx && state.y==door.ty && mode=="world","Door transition failed "+door.words);
                    Require(TryStep(0,1)&&TryStep(0,1),"Interior exit approach blocked");
                    Require(state.area==area.id&&state.x==door.DoorX&&state.y==door.ApproachY,"Door exit misaligned "+door.words);
                    doors++;
                }
            Debug.Log("DOOR_SMOKE_OK: "+doors+" animated entries, blocked facade checks and aligned returns.");
            mode="world";Travel("orchard",8,13);facing=0;
            yield return new WaitForSeconds(2f);
            for(int frame=0;frame<72;frame++)
            {
                if(frame>=12 && frame<60 && frame%4==0)
                {
                    int move=(frame-12)/4;Require(TryStep(move<6?1:-1,0),"Grass demonstration step blocked");
                }
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,"grass-"+frame.ToString("D3")+".png"));
                yield return new WaitForSeconds(.10f);
            }
            mode="world";Travel("mossbank",12,8);facing=1;
            yield return new WaitForSeconds(2f);
            for(int frame=0;frame<28;frame++)
            {
                if(frame==8)Require(TryStep(0,-1),"Door capture did not start");
                yield return new WaitForEndOfFrame();
                ScreenCapture.CaptureScreenshot(Path.Combine(folder,"door-"+frame.ToString("D3")+".png"));
                yield return new WaitForSeconds(.10f);
            }
            yield return new WaitForSeconds(.3f);
            Debug.Log("MOTION_CAPTURE_OK");Application.Quit();
        }
        IEnumerator Start()
        {
            var args=Environment.GetCommandLineArgs();
            int motionOption=Array.IndexOf(args,"--capture-motion");
            if(motionOption>=0 && motionOption+1<args.Length)
            {yield return CaptureMotion(args[motionOption+1]);yield break;}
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
