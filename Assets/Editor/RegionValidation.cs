using System;
using System.Collections.Generic;
using UnityEngine;
using PocketWilds;

public static class RegionValidation
{
    public static void Run()
    {
        int doors=0,links=0;
        var rustleFrames=new HashSet<int>();
        for(int i=0;i<4;i++)rustleFrames.Add(EnvironmentAnimation.GrassFrame(10+i*(EnvironmentAnimation.RustleDuration/4)+.01f,3,5,10));
        if(rustleFrames.Count!=4||!rustleFrames.Contains(4)||!rustleFrames.Contains(7))throw new Exception("Grass must play the full four-frame footstep reaction");
        if(EnvironmentAnimation.GrassFrame(11,3,5,10)>=4)throw new Exception("Grass must settle back to wind animation");
        foreach(var area in Region.Areas.Values)
        {
            Vector2Int start=area.exits.Count>0?new Vector2Int(area.exits[0].x,area.exits[0].y):new Vector2Int(7,11);
            var seen=new HashSet<Vector2Int>();var queue=new Queue<Vector2Int>();queue.Enqueue(start);seen.Add(start);
            var dirs=new[]{Vector2Int.up,Vector2Int.down,Vector2Int.left,Vector2Int.right};
            while(queue.Count>0)
            {
                var point=queue.Dequeue();
                foreach(var d in dirs) {var n=point+d;if(area.Walkable(n.x,n.y)&&seen.Add(n))queue.Enqueue(n);}
            }
            foreach(var e in area.exits)
            {
                if(!seen.Contains(new Vector2Int(e.x,e.y)))throw new Exception(area.id+": disconnected exit "+e.target);
                if(!Region.Areas[e.target].Walkable(e.tx,e.ty))throw new Exception(area.id+": blocked arrival "+e.target);
                links++;
            }
            foreach(var p in area.props)
            {
                if(p.target!=null)
                {
                    if(!seen.Contains(new Vector2Int(p.DoorX,p.ApproachY)))throw new Exception(area.id+": unreachable door "+p.words);
                    if(!Region.Areas[p.target].Walkable(p.tx,p.ty))throw new Exception("Blocked interior spawn");
                    if(!area.Walkable(p.DoorX,p.DoorY))throw new Exception("Door threshold is blocked");
                    if(area.Walkable(p.DoorX-1,p.DoorY)||area.Walkable(p.DoorX+1,p.DoorY))throw new Exception("Facade must block movement beside doorway");
                    var room=Region.Areas[p.target];
                    if(!room.exits.Exists(e=>e.target==area.id && e.tx==p.DoorX && e.ty==p.ApproachY))throw new Exception("Door return position is misaligned");
                    doors++;
                }
                else if(p.words!=null)
                {
                    bool accessible=false;
                    for(int x=p.x-1;x<=p.x+p.w;x++)for(int y=p.y-1;y<=p.y+p.h;y++)
                        if((x==p.x-1||x==p.x+p.w||y==p.y-1||y==p.y+p.h)&&seen.Contains(new Vector2Int(x,y))) accessible=true;
                    if(!accessible)throw new Exception(area.id+": inaccessible interaction "+p.words);
                }
            }
        }
        foreach(string id in new[]{"mossbank","alderwick","flintvale","bellwater"})
            if(!Region.Areas.ContainsKey(id))throw new Exception("Missing town");
        var saved=JsonUtility.FromJson<GameState>(JsonUtility.ToJson(new GameState{area="bellwater",x=12,y=16}));
        if(saved.area!="bellwater"||saved.x!=12)throw new Exception("Area persistence failed");
        Debug.Log("REGION_VALIDATION_OK: "+Region.Areas.Count+" areas, "+doors+" enterable buildings, "+links+" exits; all doors, interactions and connections reachable.");
    }
}
