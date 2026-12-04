using System;
using UnityEngine;

namespace PocketWilds
{
    public class PocketGame : MonoBehaviour
    {
        readonly Color light = new Color32(155, 188, 15, 255);
        readonly Color mid = new Color32(139, 172, 15, 255);
        readonly Color dark = new Color32(48, 98, 48, 255);
        readonly Color ink = new Color32(15, 56, 15, 255);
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
                if (mode == "world") WorldInput();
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
            Monster(130, 102, 0, 4);
            if (Btn(80, 184, 160, 25, "New adventure")) { state = new GameState(); active = 0; mode = "starter"; }
            if (Btn(80, 216, 160, 25, "Continue adventure"))
            {
                try { state = GameState.Load(); active = Mathf.Max(0, state.party.FindIndex(c => c.hp > 0)); mode = state.party.Count == 0 ? "starter" : "world"; }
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

        bool Blocked(int x, int y) => x <= 0 || x >= 19 || y <= 0 || y >= 17 || (y >= 9 && y <= 11 && ((x >= 3 && x <= 6) || (x >= 13 && x <= 16)));
        bool Grass(int x, int y) => y >= 2 && y <= 7 && (x < 9 || x > 11);

        void World()
        {
            for (int y = 0; y < 18; y++) for (int x = 0; x < 20; x++)
            {
                int px = x * 16, py = y * 13 + 20;
                Fill(px, py, 16, 13, Grass(x, y) ? mid : light);
                if (Blocked(x, y)) { Fill(px + 1, py + 1, 14, 11, dark); Fill(px + 4, py + 3, 8, 7, ink); }
                else if (Grass(x, y))
                {
                    Fill(px + 3, py + 5, 2, 5, dark); Fill(px + 8, py + 2, 2, 7, dark); Fill(px + 12, py + 7, 2, 4, dark);
                }
            }
            Label(2, 0, 220, 20, state.y < 9 ? "FERN ROUTE" : "MOSSBANK TOWN");
            Label(248, 0, 72, 20, "Esc: Menu");
            Fill(9 * 16, 12 * 13 + 20, 16, 13, ink);
            var white = new GUIStyle(text); white.normal.textColor = light;
            Label(9 * 16 + 3, 12 * 13 + 18, 16, 18, "+", white);
            Fill(state.x * 16 + 4, state.y * 13 + 21, 8, 5, ink);
            Fill(state.x * 16 + 2, state.y * 13 + 26, 12, 5, dark);
            Fill(state.x * 16 + 3, state.y * 13 + 31, 4, 2, ink);
            Fill(state.x * 16 + 9, state.y * 13 + 31, 4, 2, ink);
            Label(8, 258, 310, 30, "Move: arrows / WASD   Interact: Z / Enter");
        }

        void WorldInput()
        {
            var e = Event.current;
            if (e.type != EventType.KeyDown) return;
            if (e.keyCode == KeyCode.Escape) { mode = "menu"; e.Use(); return; }
            if (e.keyCode == KeyCode.Z || e.keyCode == KeyCode.Return)
            {
                if (Math.Abs(state.x - 9) + Math.Abs(state.y - 12) <= 1)
                {
                    foreach (var c in state.party) c.hp = c.MaxHp;
                    state.capsules = Mathf.Max(10, state.capsules);
                    Say("Your party is rested. Capsules refilled. Good luck on Fern Route!");
                }
                else Say("Mossbank sign: wild creatures hide in northern grass. Weaken them before using a capsule!");
                e.Use(); return;
            }
            int dx = 0, dy = 0;
            if (e.keyCode == KeyCode.LeftArrow || e.keyCode == KeyCode.A) dx = -1;
            if (e.keyCode == KeyCode.RightArrow || e.keyCode == KeyCode.D) dx = 1;
            if (e.keyCode == KeyCode.UpArrow || e.keyCode == KeyCode.W) dy = -1;
            if (e.keyCode == KeyCode.DownArrow || e.keyCode == KeyCode.S) dy = 1;
            if ((dx == 0 && dy == 0) || Time.unscaledTime < nextMove) return;
            e.Use(); nextMove = Time.unscaledTime + .12f;
            if (Blocked(state.x + dx, state.y + dy)) return;
            state.x += dx; state.y += dy;
            if (Grass(state.x, state.y) && UnityEngine.Random.value < .18f)
            {
                wild = new Creature(species[UnityEngine.Random.Range(0, 3)], UnityEngine.Random.Range(3, 7));
                message = "A wild " + wild.species + " appeared!"; mode = "battle";
            }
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
                state.x = 10; state.y = 13;
                Say("Your party fainted. You returned to Mossbank and recovered.");
            }
        }

        void Menu()
        {
            Panel(22, 26, 276, 226);
            Label(34, 35, 250, 26, "YOUR COMPANIONS", heading);
            for (int i = 0; i < state.party.Count; i++)
            {
                var c = state.party[i];
                if (Btn(34, 68 + i * 21, 250, 20, (i == active ? "> " : "") + c.species + "  Lv " + c.level + "   HP " + c.hp + "/" + c.MaxHp) && c.hp > 0) active = i;
            }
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
        bool Btn(int x, int y, int w, int h, string value) => GUI.Button(new Rect(x, y, w, h), value, button);
    }
}
