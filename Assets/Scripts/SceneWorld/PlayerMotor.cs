using UnityEngine;

namespace PocketWilds
{
    public class PlayerMotor : MonoBehaviour
    {
        public SpriteRenderer body;
        public Sprite[] standing;
        public Sprite[] walking;
        [Range(.08f,.25f)] public float stepSeconds = .13f;
        public Vector2Int Cell { get; private set; }
        public Vector2Int Facing { get; private set; } = Vector2Int.down;
        public bool Moving { get; private set; }
        public bool ExternalControl { get; set; }
        readonly DirectionBuffer input = new DirectionBuffer();
        readonly Vector2Int[] directions = { Vector2Int.left, Vector2Int.right, Vector2Int.up, Vector2Int.down };
        readonly KeyCode[] keys = { KeyCode.LeftArrow, KeyCode.RightArrow, KeyCode.UpArrow, KeyCode.DownArrow };
        readonly KeyCode[] aliases = { KeyCode.A, KeyCode.D, KeyCode.W, KeyCode.S };
        readonly bool[] wasHeld = new bool[4];
        Vector2Int destination;
        Vector3 origin;
        float progress;
        int stride;
        SceneWorld world;
        public static Vector3 Feet(Vector2Int cell) => new Vector3(cell.x + .5f, -cell.y - 1f, 0);
        public static Vector2Int At(Vector3 feet) => new Vector2Int(Mathf.FloorToInt(feet.x), Mathf.FloorToInt(-feet.y - .001f));
        public void Bind(SceneWorld owner) { world = owner; Snap(At(transform.position)); }
        public void Snap(Vector2Int cell)
        {
            Cell = cell; destination = cell; transform.position = Feet(cell);
            Moving = false; progress = 0; input.Clear(); UpdateSprite();
        }
        public void Face(Vector2Int direction) { Facing = direction; UpdateSprite(); }
        void Update()
        {
            if (world == null) return;
            if (!world.ControlsAllowed || ExternalControl)
            {
                input.Clear();
                for (int i=0;i<4;i++) wasHeld[i]=false;
                if (!ExternalControl && Moving) Advance(Time.deltaTime);
                return;
            }
            for (int i=0;i<4;i++)
            {
                bool down=Input.GetKey(keys[i])||Input.GetKey(aliases[i]);
                if (down && (!wasHeld[i]||Input.GetKeyDown(keys[i])||Input.GetKeyDown(aliases[i]))) input.Press(directions[i],Time.unscaledTime);
                if (!down && wasHeld[i]) input.Release(directions[i]);
                wasHeld[i]=down;
            }
            float remainder = Time.deltaTime;
            if (Moving) remainder = Advance(remainder);
            if (!Moving)
            {
                var direction=input.Consume(Time.unscaledTime);
                if(direction!=Vector2Int.zero && BeginStep(direction) && Moving && remainder>0) Advance(remainder);
            }
        }
        // Input uses screen directions; map Y increases downward.
        public bool BeginStep(Vector2Int direction, bool allowPortal = true)
        {
            Face(direction);
            var delta=new Vector2Int(direction.x,-direction.y);
            var next=Cell+delta;
            var portal=world.area.PortalAt(next);
            if(allowPortal && portal!=null && portal.CanEnter(Cell)) { world.Enter(portal); return true; }
            if(!world.area.IsWalkable(next)) return false;
            world.area.Rustle(Cell); world.area.Rustle(next);
            origin=transform.position; destination=next; progress=0; Moving=true; stride++;
            return true;
        }
        public void BeginPortalStep(Vector2Int cell)
        { origin=transform.position; destination=cell; progress=0; Moving=true; stride++; }
        public float Advance(float seconds)
        {
            float needed=stepSeconds-progress;
            progress+=seconds;
            float t=Mathf.Clamp01(progress/stepSeconds);
            transform.position=Vector3.Lerp(origin,Feet(destination),t);
            if(progress>=stepSeconds) {Cell=destination; Moving=false;transform.position=Feet(Cell);}
            UpdateSprite();
            return Moving?0:Mathf.Max(0,seconds-needed);
        }
        void UpdateSprite()
        {
            if(body==null||standing==null||standing.Length<4)return;
            int direction=Facing==Vector2Int.up?1:Facing==Vector2Int.left?2:Facing==Vector2Int.right?3:0;
            float t=progress/stepSeconds;
            body.sprite=Moving&&t>.1f&&t<.9f&&walking.Length==4?walking[direction]:standing[direction];
            body.transform.position=new Vector3(Mathf.Round(transform.position.x*16)/16,Mathf.Round(transform.position.y*16)/16,0);
            body.flipX=(direction<2 && (stride&1)==1 && Moving);
            body.sortingOrder=Mathf.RoundToInt(-transform.position.y*10)+2;
        }
        void OnApplicationFocus(bool focus)
        { if(!focus) {input.Clear();for(int i=0;i<4;i++)wasHeld[i]=false;} }
    }
}
