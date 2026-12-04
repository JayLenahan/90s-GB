using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace PocketWilds
{
    [Serializable]
    public class Creature
    {
        public string species;
        public int level = 5, hp = 25, xp;
        public int MaxHp => 10 + level * 3;
        public Creature(string name, int rank) { species = name; level = rank; hp = MaxHp; }
        public void Reward(int amount)
        {
            xp += amount;
            while (xp >= level * 8) { xp -= level * 8; level++; hp = MaxHp; }
        }
    }

    [Serializable]
    public class GameState
    {
        public int version = 4, x = 10, y = 11, capsules = 10, wins;
        public string area = "mossbank";
        public List<Creature> party = new List<Creature>();
        public static string SavePath => Path.Combine(Application.persistentDataPath, "pocket-wilds.json");
        public void Save()
        {
            string temp = SavePath + ".tmp";
            File.WriteAllText(temp, JsonUtility.ToJson(this, true));
            File.Copy(temp, SavePath, true);
            File.Delete(temp);
        }
        public static GameState Load()
        {
            if (!File.Exists(SavePath)) return new GameState();
            var state = JsonUtility.FromJson<GameState>(File.ReadAllText(SavePath));
            if (state != null && (state.version >= 1 && state.version < 4)) { state.version = 4; state.area = "mossbank"; state.x = 10; state.y = 11; }
            if (state == null || state.version != 4 || state.party == null || state.party.Count > 6 ||
                string.IsNullOrEmpty(state.area) || state.x < 0 || state.y < 0 || state.x > 255 || state.y > 255 || state.capsules < 0)
                throw new InvalidDataException("Save data is invalid.");
            foreach (var c in state.party)
                if (c == null || c.level < 1 || c.level > 100 || c.hp < 0 || c.hp > c.MaxHp)
                    throw new InvalidDataException("Creature data is invalid.");
            return state;
        }
    }
}
