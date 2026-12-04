using UnityEngine;
using UnityEngine.UIElements;
namespace PocketWilds
{
    public class WorldHUD : MonoBehaviour
    {
        public UIDocument document;
        SceneWorld world;
        VisualElement root,title,menu,dialogue,map,fade;
        public bool BlocksInput => Visible(title)||Visible(menu)||Visible(dialogue)||Visible(map);
        static bool Visible(VisualElement element) => element!=null && element.style.display!=DisplayStyle.None;
        static void Show(VisualElement element,bool show) {if(element!=null)element.style.display=show?DisplayStyle.Flex:DisplayStyle.None;}
        public void Bind(SceneWorld owner)
        {
            world=owner;root=document.rootVisualElement;
            title=root.Q("title");menu=root.Q("menu");dialogue=root.Q("dialogue");map=root.Q("region");fade=root.Q("fade");
            root.Q<Button>("new-game").clicked+=world.NewGame;
            root.Q<Button>("continue-game").clicked+=world.ContinueGame;
            root.Q<Button>("save").clicked+=world.Save;
            root.Q<Button>("resume").clicked+=Close;
            root.Q<Button>("map").clicked+=ShowMap;
            root.Q<Button>("close-map").clicked+=Close;
            root.Q<Button>("next").clicked+=AdvanceDialogue;
            Close();
        }
        public void Close() {Show(title,false);Show(menu,false);Show(dialogue,false);Show(map,false);}
        public void ShowTitle(bool show) {Close();Show(title,show);}
        public void ToggleMenu() {bool was=Visible(menu)||Visible(map)||Visible(dialogue);Close();if(!was)Show(menu,true);}
        public void ShowMap() {Close();root.Q<Label>("location").text="Current location: "+world.area.displayName;Show(map,true);}
        public void Say(string speaker,string text)
        {Close();root.Q<Label>("speaker").text=speaker;root.Q<Label>("dialogue-text").text=text;Show(dialogue,true);}
        public void AdvanceDialogue() {if(Visible(dialogue))Close();}
        public void Fade(float opacity) {if(fade!=null)fade.style.opacity=Mathf.Clamp01(opacity);}
    }
}
