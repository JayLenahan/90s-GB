using UnityEngine;

namespace PocketWilds
{
    public class ScenePortal : MonoBehaviour
    {
        public string destinationScene;
        public string destinationSpawn = "Entry";
        public bool doorway;
        public Vector2Int approachOffset = new Vector2Int(0,1);
        public SpriteRenderer door;
        public Sprite[] frames;
        public Vector2Int Cell => PlayerMotor.At(transform.position);
        public bool CanEnter(Vector2Int from) => !doorway || from==Cell+approachOffset;
        public void SetOpen(float progress)
        {if(door!=null&&frames.Length>0)door.sprite=frames[Mathf.Clamp(Mathf.RoundToInt(progress*(frames.Length-1)),0,frames.Length-1)];}
    }
}
