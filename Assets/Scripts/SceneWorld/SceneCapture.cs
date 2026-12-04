using System.Collections;
using UnityEngine;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
using System;
using System.IO;
using UnityEngine.SceneManagement;
#endif
namespace PocketWilds
{
    public static class SceneCapture
    {
        static int travelPhase;
        static string roomUnderTest;
        static string expectedArrival;
        public static IEnumerator Run(SceneWorld world)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            var args=Environment.GetCommandLineArgs();int option=Array.IndexOf(args,"--scene-capture");
            if(option<0||option+1>=args.Length)yield break;
            var folder=args[option+1];Directory.CreateDirectory(folder);
            GameSession.Started=true;world.hud.Close();
            yield return new WaitForSeconds(.5f);
            if(travelPhase!=0)
            {
                if(world.player.Cell!=PlayerMotor.At(world.area.Spawn(expectedArrival).position))
                    throw new Exception("Incorrect arrival after scene transition: "+world.area.areaId);
                if(travelPhase==1)
                {
                    var doorway=Array.Find(world.area.portals,p=>p.destinationScene==roomUnderTest);
                    if(doorway==null)throw new Exception("Missing return door: "+roomUnderTest);
                    world.player.Snap(doorway.Cell+doorway.approachOffset);
                    expectedArrival=doorway.destinationSpawn;travelPhase=2;
                    world.Enter(doorway);yield break;
                }
                Debug.Log("NATIVE_DOOR_ROUNDTRIP_OK: "+roomUnderTest);travelPhase=0;
                Next(world);yield break;
            }
            yield return new WaitForEndOfFrame();
            ScreenCapture.CaptureScreenshot(Path.Combine(folder,world.area.areaId+".png"));
            yield return new WaitForSeconds(.25f);
            if(world.area.interior)
            {
                var portal=world.area.portals[0];roomUnderTest=SceneManager.GetActiveScene().name;
                expectedArrival=portal.destinationSpawn;travelPhase=1;
                world.player.Snap(portal.Cell+Vector2Int.up);world.Enter(portal);yield break;
            }
            Next(world);
#else
            yield break;
#endif
        }
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        static void Next(SceneWorld world)
        {
            var records=world.catalog.areas;int index=Array.FindIndex(records,a=>a.id==world.area.areaId);
            if(index+1<records.Length)SceneManager.LoadScene(records[index+1].scene);
            else {Debug.Log("NATIVE_SCENE_CAPTURE_OK: "+records.Length+" serialized scenes rendered");Application.Quit();}
        }
#endif
    }
}
