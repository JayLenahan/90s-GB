using UnityEngine;
namespace PocketWilds
{
    public static class GameSession
    {
        public static GameState State=new GameState();
        public static bool Started, Travelling;
        public static string PendingSpawn;
        public static Vector2Int? PendingCell;
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Reset() {State=new GameState();Started=false;Travelling=false;PendingSpawn=null;PendingCell=null;}
    }
}
