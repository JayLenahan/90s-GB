using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Tilemaps;
using PocketWilds;

public static class SceneValidation
{
    static void Check(bool condition,string message){if(!condition)throw new Exception(message);}
    [MenuItem("Pocket Wilds/Validate authored scenes")]
    public static void Validate()
    {
        ValidateInput();
        var catalog=AssetDatabase.LoadAssetAtPath<SceneCatalog>("Assets/SceneCatalog.asset");Check(catalog!=null,"Scene catalog missing");
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        Check(paths.Length==22,"Expected seven outdoor scenes and fifteen interiors");
        var arrivals=new Dictionary<string,HashSet<string>>();var destinations=new List<Tuple<string,string,string>>();
        int buildings=0,rooms=0,renderers=0;var floorPlans=new HashSet<string>();
        foreach(string path in paths)
        {
            EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            foreach(var collider in UnityEngine.Object.FindObjectsByType<TilemapCollider2D>(FindObjectsSortMode.None))collider.ProcessTilemapChanges();
            Physics2D.SyncTransforms();
            var world=UnityEngine.Object.FindFirstObjectByType<SceneWorld>();Check(world!=null,path+": missing scene services");
            var area=world.area;Check(area.ground!=null&&area.ground.GetUsedTilesCount()>0,path+": empty Tilemap");
            var sprites=UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None);renderers+=sprites.Length;
            Check(sprites.Length>5,path+": no placed sprite content");Check(sprites.All(s=>s.sprite!=null),path+": missing sprite reference");
            foreach(var portal in area.portals)Check(!string.IsNullOrEmpty(portal.destinationScene),path+": empty portal destination");
            var start=PlayerMotor.At(area.defaultSpawn.position);Check(area.IsWalkable(start),path+": default spawn blocked at "+start);
            var reachable=new HashSet<Vector2Int>{start};var queue=new Queue<Vector2Int>();queue.Enqueue(start);
            var directions=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
            while(queue.Count>0)
            {
                var point=queue.Dequeue();foreach(var d in directions){var n=point+d;if(!reachable.Contains(n)&&area.IsWalkable(n)){reachable.Add(n);queue.Enqueue(n);}}
            }
            var pointNames=new HashSet<string>();
            foreach(var spawn in area.spawnPoints)
            {
                Check(pointNames.Add(spawn.name),path+": duplicate spawn name "+spawn.name);
                Check(reachable.Contains(PlayerMotor.At(spawn.position)),path+": unreachable arrival "+spawn.name+" at "+PlayerMotor.At(spawn.position));
            }
            arrivals[Path.GetFileNameWithoutExtension(path)]=pointNames;
            foreach(var portal in area.portals)
            {
                Check(reachable.Contains(portal.Cell),path+": unreachable portal "+portal.name+" at "+portal.Cell);
                destinations.Add(Tuple.Create(Path.GetFileNameWithoutExtension(path),portal.destinationScene,portal.destinationSpawn));
                if(portal.doorway)
                {
                    Check(reachable.Contains(portal.Cell+portal.approachOffset),path+": doorway approach blocked");
                    Check(!area.IsWalkable(portal.Cell+Vector2Int.left)&&!area.IsWalkable(portal.Cell+Vector2Int.right),path+": wall beside door is walkable");buildings++;
                }
            }
            foreach(var item in UnityEngine.Object.FindObjectsByType<WorldInteractable>(FindObjectsSortMode.None))
            {
                var bounds=new Bounds(item.transform.position,Vector3.zero);
                foreach(var c in item.GetComponentsInChildren<Collider2D>())bounds.Encapsulate(c.bounds);
                bool accessible=false;
                foreach(var cell in reachable)
                {
                    Vector2 point=(Vector2)PlayerMotor.Feet(cell)+new Vector2(0,.5f);
                    if(bounds.SqrDistance(point)<1.1f){accessible=true;break;}
                }
                Check(accessible,path+": inaccessible interaction "+item.name);
            }
            if(area.interior)
            {
                rooms++;Check(area.grass.Length==0,path+": outdoor grass in an interior");
                Check(!sprites.Any(s=>s.sprite.name=="World_09"||s.sprite.name.StartsWith("Motion_1")),path+": outdoor flowers in an interior");
                Check(sprites.Count(s=>s.sprite.name.StartsWith("Furniture_"))>=5,path+": room lacks appropriate furniture");
                string signature=string.Join(";",sprites.Where(s=>s.sprite.name.StartsWith("Furniture_")).OrderBy(s=>s.sprite.name).Select(s=>s.sprite.name+":"+s.transform.position));
                Check(floorPlans.Add(signature),path+": duplicated interior layout");
            }
            // Exercise the actual native controller against the placed physics geometry.
            world.player.Bind(world);world.player.Snap(start);
            bool tested=false;
            foreach(var direction in directions)
            {
                var target=start+new Vector2Int(direction.x,-direction.y);
                if(!area.IsWalkable(target)||area.PortalAt(target)!=null)continue;
                Check(world.player.BeginStep(direction,false),path+": immediate step rejected");
                var before=world.player.transform.position;world.player.Advance(1f/60);
                Check(world.player.transform.position!=before,path+": input did not move on the first tick");
                world.player.Advance(.2f);Check(world.player.Cell==target&&!world.player.Moving,path+": step did not end on grid");
                Check(world.player.BeginStep(-direction,false),path+": reverse step was delayed");world.player.Advance(.2f);
                Check(world.player.Cell==start,path+": reverse step did not return");tested=true;break;
            }
            Check(tested,path+": no movement test direction available");
        }
        foreach(var link in destinations)Check(arrivals.ContainsKey(link.Item2)&&arrivals[link.Item2].Contains(link.Item3),link.Item1+": missing destination "+link.Item2+" / "+link.Item3);
        Check(buildings==15&&rooms==15,"Incorrect building or interior count");
        EditorSceneManager.OpenScene("Assets/Scenes/Main.unity",OpenSceneMode.Single);
        Debug.Log("NATIVE_SCENE_VALIDATION_OK: 22 serialized scenes, 15 distinct furnished interiors, 15 aligned doorways, "+renderers+" SpriteRenderers; navigation, arrivals, furniture, and immediate movement passed.");
    }
    static void ValidateInput()
    {
        var input=new DirectionBuffer();input.Press(Vector2Int.left,0);Check(input.Consume(0)==Vector2Int.left,"Initial tap lost");
        input.Press(Vector2Int.right,.04f);Check(input.Consume(.05f)==Vector2Int.right,"Newest direction must override held left");
        input.Release(Vector2Int.right);Check(input.Consume(.06f)==Vector2Int.left,"Held direction should resume after newer key releases");
        input.Release(Vector2Int.left);Check(input.Consume(.07f)==Vector2Int.zero,"Released keys caused an extra step");
        input.Press(Vector2Int.up,.1f);input.Release(Vector2Int.up);Check(input.Consume(.18f)==Vector2Int.up,"Short turn pressed during a step was lost");
        Check(input.Consume(.19f)==Vector2Int.zero,"Buffered tap repeated");
        input.Press(Vector2Int.down,.2f);input.Release(Vector2Int.down);Check(input.Consume(.5f)==Vector2Int.zero,"Expired tap caused phantom movement");
        Debug.Log("DIRECTION_BUFFER_OK: immediate taps, newest-held priority, quick turns, release and expiry.");
    }
    [MenuItem("Pocket Wilds/Build Mac development player")]
    public static void Build()
    {
        Validate();
        var paths=EditorBuildSettings.scenes.Where(s=>s.enabled).Select(s=>s.path).ToArray();
        var report=BuildPipeline.BuildPlayer(paths,"Builds/PocketWilds.app",BuildTarget.StandaloneOSX,BuildOptions.Development);
        Check(report.summary.result==UnityEditor.Build.Reporting.BuildResult.Succeeded,"Native scene build failed");Debug.Log("NATIVE_SCENE_BUILD_OK");
    }
}
