using System;
using UnityEngine;

namespace PocketWilds
{
    public partial class PocketGame : MonoBehaviour
    {
        readonly Color light = new Color32(224, 239, 177, 255);
        readonly Color mid = new Color32(145, 174, 105, 255);
        readonly Color dark = new Color32(71, 102, 74, 255);
        readonly Color ink = new Color32(32, 56, 47, 255);
        readonly string[] species = { "Spriglet", "Embercub", "Ripplefin" };
        GameState state = new GameState();
        Creature wild;
        string mode = "title", message = "A small adventure awaits.", afterMessage = "world";
        int active;
        float nextMove;
        GUIStyle text, heading, button;
        Creature Lead => state.party[active];

        void OnGUI()
        {
            float scale = Mathf.Min(Screen.width / 320f, Screen.height / 288f);
            GUI.matrix = Matrix4x4.TRS(new Vector3((Screen.width - 320 * scale) / 2, (Screen.height - 288 * scale) / 2), Quaternion.identity, Vector3.one * scale);
            text = new GUIStyle(GUI.skin.label) { fontSize = 10, wordWrap = true };
            text.normal.textColor = ink;
            heading = new GUIStyle(text) { fontSize = 18, fontStyle = FontStyle.Bold };
            button = new GUIStyle(GUI.skin.button) { fontSize = 11 };
            button.normal.textColor = ink;
            GUI.backgroundColor = light;
            Fill(0, 0, 320, 288, light);
            if (mode == "title") Title();
            else if (mode == "starter") Starters();
            else if (mode == "battle") Battle();
            else
            {
                World();
                if (mode == "region") RegionMap();
                if (mode == "menu") Menu();
                if (mode == "message")
                {
                    Panel(8, 209, 304, 71);
                    Label(16, 215, 286, 40, message);
                    if (Btn(220, 256, 82, 19, "Continue") || Confirm()) mode = afterMessage;
                }
            }
        }

        void Title()
        {
            Label(28, 30, 280, 30, "POCKET WILDS", heading);
            Label(30, 60, 270, 30, "A Game Boy inspired creature adventure");
            Atlas(Resources.Load<Texture2D>("Art/WorldAtlas"), 4, new Rect(116, 87, 88, 88));
            if (Btn(80, 184, 160, 25, "New adventure")) { state = new GameState(); active = 0; mode = "world"; ResetWalk(); }
            if (Btn(80, 216, 160, 25, "Continue adventure"))
            {
                try { state = GameState.Load(); active = Mathf.Max(0, state.party.FindIndex(c => c.hp > 0)); mode = "world"; ResetWalk(); }
                catch (Exception e) { message = "Could not load save: " + e.Message; }
            }
            Label(12, 250, 296, 36, message);
        }

        void Starters()
        {
            Label(18, 20, 290, 30, "Choose your companion", heading);
            Label(18, 54, 284, 35, "Professor Fern has three young creatures ready to explore.");
            for (int i = 0; i < 3; i++)
            {
                Monster(35 + i * 100, 105, i, 3);
                if (Btn(10 + i * 104, 169, 98, 27, species[i]))
                {
                    state.party.Add(new Creature(species[i], 5));
                    Say("Welcome to Mossbank! Walk north into tall grass. Visit the + station to heal and refill capsules.");
                }
            }
            Label(18, 220, 286, 50, "Arrow keys / WASD: walk\nZ / Enter: interact • Esc: party and save\nMouse: select menu and battle actions");
        }

        void Battle()
        {
            Label(15, 15, 180, 22, wild.species + "   Lv " + wild.level);
            Bar(15, 40, wild.hp, wild.MaxHp);
            Monster(228, 55, Array.IndexOf(species, wild.species), 4);
            Monster(40, 130, Array.IndexOf(species, Lead.species), 4);
            Label(174, 135, 145, 25, Lead.species + "  Lv " + Lead.level);
            Bar(174, 162, Lead.hp, Lead.MaxHp);
            Label(174, 176, 145, 20, Lead.hp + " / " + Lead.MaxHp + " HP");
            Panel(8, 205, 304, 75);
            Label(16, 210, 288, 30, message);
            if (Btn(16, 246, 64, 25, "Fight"))
            {
                int damage = UnityEngine.Random.Range(3, 7) + Lead.level;
                wild.hp = Mathf.Max(0, wild.hp - damage);
                if (wild.hp == 0)
                {
                    int oldLevel = Lead.level;
                    Lead.Reward(wild.level * 5); state.wins++;
                    Say("Victory! Gained " + wild.level * 5 + " XP." + (Lead.level > oldLevel ? " Grew to level " + Lead.level + "!" : ""));
                }
                else Retaliate("Hit for " + damage + ".");
            }
            if (Btn(86, 246, 78, 25, "Catch " + state.capsules))
            {
                if (state.capsules <= 0) message = "No capsules! Visit the healing station.";
                else if (state.party.Count >= 6) message = "Your party is full (6).";
                else
                {
                    state.capsules--;
                    if (UnityEngine.Random.value < .2f + .65f * (1 - (float)wild.hp / wild.MaxHp))
                    { state.party.Add(wild); Say(wild.species + " joined your party!"); }
                    else Retaliate("It escaped the capsule!");
                }
            }
            if (Btn(170, 246, 64, 25, "Switch"))
            {
                int next = NextHealthy();
                if (next == active) message = "No other healthy companions.";
                else { active = next; Retaliate("Go, " + Lead.species + "!"); }
            }
            if (Btn(240, 246, 64, 25, "Run")) Say("You safely returned to the route.");
        }

        int NextHealthy()
        {
            for (int i = 1; i < state.party.Count; i++)
            { int n = (active + i) % state.party.Count; if (state.party[n].hp > 0) return n; }
            return active;
        }

        void Retaliate(string prefix)
        {
            int damage = UnityEngine.Random.Range(2, 5) + wild.level / 2;
            Lead.hp = Mathf.Max(0, Lead.hp - damage);
            message = prefix + " Wild attack: " + damage + " damage.";
            if (Lead.hp > 0) return;
            int next = NextHealthy();
            if (next != active) { active = next; message = "Companion fainted! Go, " + Lead.species + "!"; }
            else
            {
                foreach (var c in state.party) c.hp = c.MaxHp;
                state.area = "mossbank"; state.x = 19; state.y = 23; ResetWalk();
                Say("Your party fainted. You returned to Mossbank and recovered.");
            }
        }

        void Menu()
        {
            Panel(22, 26, 276, 246);
            Label(34, 35, 250, 26, "YOUR COMPANIONS", heading);
            for (int i = 0; i < state.party.Count; i++)
            {
                var c = state.party[i];
                if (Btn(34, 68 + i * 21, 250, 20, (i == active ? "> " : "") + c.species + "  Lv " + c.level + "   HP " + c.hp + "/" + c.MaxHp) && c.hp > 0) active = i;
            }
            if (state.party.Count == 0) Label(34, 72, 248, 75, "World exploration build. Creature designs and encounters are on hold. Explore all four towns, talk to locals, and enter the buildings.");
            if (Btn(34, 236, 250, 24, "Region map [M]")) mode = "region";
            if (Btn(34, 202, 120, 30, "Save game"))
            {
                try { state.Save(); Say("Adventure saved."); }
                catch (Exception e) { Say("Save failed: " + e.Message); }
            }
            if (Btn(164, 202, 120, 30, "Return")) mode = "world";
            if (Event.current.type == EventType.KeyDown && Event.current.keyCode == KeyCode.Escape) { mode = "world"; Event.current.Use(); }
        }

        void Monster(int x, int y, int kind, int size)
        {
            string[] pixels = kind == 0 ? new[] { "00100100", "00111100", "01111110", "11011011", "11111111", "01111110", "00111100", "01100110" }
                : kind == 1 ? new[] { "01000010", "01111110", "11111111", "11011011", "11111111", "01111110", "01111110", "11000011" }
                : new[] { "00011000", "00111100", "01111110", "11011011", "11111111", "01111110", "00111100", "00011000" };
            for (int row = 0; row < 8; row++) for (int col = 0; col < 8; col++)
                if (pixels[row][col] == '1') Fill(x + col * size, y + row * size, size, size, row == 3 ? ink : dark);
        }
        void Bar(int x, int y, int hp, int max) { Fill(x, y, 120, 7, ink); Fill(x + 1, y + 1, 118 * (float)hp / max, 5, mid); }
        void Say(string value) { message = value; afterMessage = "world"; mode = "message"; }
        bool Confirm() { var e = Event.current; if (e.type != EventType.KeyDown || (e.keyCode != KeyCode.Z && e.keyCode != KeyCode.Return)) return false; e.Use(); return true; }
        void Panel(int x, int y, int w, int h) { Fill(x, y, w, h, ink); Fill(x + 2, y + 2, w - 4, h - 4, light); }
        void Fill(float x, float y, float w, float h, Color color) { GUI.color = color; GUI.DrawTexture(new Rect(x, y, w, h), Texture2D.whiteTexture); GUI.color = Color.white; }
        void Label(int x, int y, int w, int h, string value, GUIStyle style = null) => GUI.Label(new Rect(x, y, w, h), value, style ?? text);
        bool Btn(int x, int y, int w, int h, string value)
        {
            var rect = new Rect(x,y,w,h);
            Fill(x,y,w,h,ink);
            Fill(x+1,y+1,w-2,h-2,rect.Contains(Event.current.mousePosition)?mid:light);
            var style = new GUIStyle(text) { alignment = TextAnchor.MiddleCenter, wordWrap = false };
            GUI.Label(rect,value,style);
            return GUI.Button(rect,GUIContent.none,GUIStyle.none);
        }
    }
}
