using UnityEngine;
namespace PocketWilds
{
    [System.Serializable] public class AreaRecord
    {
        public string id, scene, label;
        public bool town, exterior;
    }
    [CreateAssetMenu(menuName="Pocket Wilds/Scene Catalog")]
    public class SceneCatalog : ScriptableObject
    {
        public AreaRecord[] areas;
        public AreaRecord Find(string id) {foreach(var record in areas)if(record.id==id)return record;return null;}
    }
}
