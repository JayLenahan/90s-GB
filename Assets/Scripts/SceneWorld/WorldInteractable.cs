using UnityEngine;

namespace PocketWilds
{
    public class WorldInteractable : MonoBehaviour
    {
        public string speaker;
        [TextArea(3,8)] public string dialogue;
        public bool heals;
        public void Interact(SceneWorld world)
        {
            if(heals) {foreach(var c in GameSession.State.party)c.hp=c.MaxHp;GameSession.State.capsules=Mathf.Max(10,GameSession.State.capsules);}
            world.hud.Say(speaker,dialogue);
        }
    }
}
