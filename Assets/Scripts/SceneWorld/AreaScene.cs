using UnityEngine;
using UnityEngine.Tilemaps;

namespace PocketWilds
{
    public class AreaScene : MonoBehaviour
    {
        public string areaId, displayName, description;
        public Vector2Int size;
        public bool interior;
        public Transform defaultSpawn;
        public Transform[] spawnPoints;
        public ScenePortal[] portals;
        public GrassVisual[] grass;
        public Tilemap ground;
        public Tilemap collision;
        public bool IsWalkable(Vector2Int cell)
        {
            if(cell.x<0||cell.y<0||cell.x>=size.x||cell.y>=size.y)return false;
            var hits=Physics2D.OverlapBoxAll((Vector2)PlayerMotor.Feet(cell)+new Vector2(0,.4f),new Vector2(.65f,.65f),0);
            foreach(var hit in hits)if(!hit.isTrigger)return false;
            return true;
        }
        public ScenePortal PortalAt(Vector2Int cell)
        { foreach(var portal in portals)if(portal.Cell==cell)return portal;return null; }
        public Transform Spawn(string id)
        { foreach(var spawn in spawnPoints)if(spawn.name==id)return spawn;return defaultSpawn; }
        public void Rustle(Vector2Int cell)
        { foreach(var patch in grass)if(PlayerMotor.At(patch.transform.position)==cell)patch.React(); }
    }
}
