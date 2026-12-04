using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace PocketWilds
{
    [DefaultExecutionOrder(-100)]
    public class SceneWorld : MonoBehaviour
    {
        public AreaScene area;
        public PlayerMotor player;
        public WorldHUD hud;
        public SceneCatalog catalog;
        public bool titleOnFirstVisit;
        public bool ControlsAllowed => GameSession.Started && !GameSession.Travelling && !hud.BlocksInput;
        void Start()
        {
            Physics2D.SyncTransforms();player.Bind(this);hud.Bind(this);
            var spawn=area.Spawn(GameSession.PendingSpawn);
            var cell=GameSession.PendingCell??PlayerMotor.At(spawn.position);
            if(!area.IsWalkable(cell))cell=PlayerMotor.At(area.defaultSpawn.position);
            player.Snap(cell);GameSession.PendingSpawn=null;GameSession.PendingCell=null;GameSession.Travelling=false;
            if(!titleOnFirstVisit)GameSession.Started=true;
            hud.ShowTitle(!GameSession.Started);hud.Fade(0);
            StartCoroutine(SceneCapture.Run(this));
        }
        void Update()
        {
            if(!GameSession.Started||GameSession.Travelling)return;
            if(Input.GetKeyDown(KeyCode.Escape)){hud.ToggleMenu();return;}
            if(hud.BlocksInput)
            {if(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return))hud.AdvanceDialogue();return;}
            if(Input.GetKeyDown(KeyCode.M)){hud.ShowMap();return;}
            if(!player.Moving&&(Input.GetKeyDown(KeyCode.Z)||Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space)))Interact();
        }
        public void Interact()
        {
            var front=player.Cell+new Vector2Int(player.Facing.x,-player.Facing.y);
            var portal=area.PortalAt(front);
            if(portal!=null&&portal.CanEnter(player.Cell)){Enter(portal);return;}
            var hits=Physics2D.OverlapBoxAll((Vector2)PlayerMotor.Feet(front)+new Vector2(0,.4f),new Vector2(.7f,.7f),0);
            foreach(var hit in hits)
            {
                var item=hit.GetComponentInParent<WorldInteractable>();
                if(item!=null){item.Interact(this);return;}
            }
        }
        public void Enter(ScenePortal portal)
        {if(GameSession.Travelling)return;StartCoroutine(Travel(portal));}
        IEnumerator Travel(ScenePortal portal)
        {
            GameSession.Travelling=true;player.ExternalControl=true;
            if(portal.doorway)
            {
                float t=0;while(t<.4f){t+=Time.deltaTime;portal.SetOpen(t/.4f);yield return null;}
            }
            player.BeginPortalStep(portal.Cell);
            while(player.Moving){player.Advance(Time.deltaTime);yield return null;}
            float fade=0;while(fade<.15f){fade+=Time.deltaTime;hud.Fade(fade/.15f);yield return null;}
            GameSession.PendingSpawn=portal.destinationSpawn;
            SceneManager.LoadScene(portal.destinationScene);
        }
        public void NewGame()
        {
            GameSession.State=new GameState();GameSession.Started=true;
            if(area.areaId!="mossbank") {GameSession.PendingSpawn="Entry";SceneManager.LoadScene("Main");return;}
            player.Snap(PlayerMotor.At(area.defaultSpawn.position));hud.Close();
        }
        public void ContinueGame()
        {
            try
            {
                var saved=GameState.Load();var record=catalog.Find(saved.area);
                if(record==null)throw new System.IO.InvalidDataException("This saved area no longer exists.");
                GameSession.State=saved;GameSession.Started=true;GameSession.PendingCell=new Vector2Int(saved.x,saved.y);
                SceneManager.LoadScene(record.scene);
            }
            catch(System.Exception e){hud.Say("Save game",e.Message);}
        }
        public void Save()
        {
            try {GameSession.State.area=area.areaId;GameSession.State.x=player.Cell.x;GameSession.State.y=player.Cell.y;GameSession.State.Save();hud.Say("Adventure saved","Your position and party have been saved.");}
            catch(System.Exception e){hud.Say("Could not save",e.Message);}
        }
    }
}
