using System.Collections.Generic;
using UnityEngine;

namespace PocketWilds
{
    public sealed class DirectionBuffer
    {
        readonly List<Vector2Int> held = new List<Vector2Int>();
        Vector2Int buffered;
        float expires;
        public void Press(Vector2Int direction, float now)
        {
            held.Remove(direction); held.Add(direction);
            buffered = direction; expires = now + .18f;
        }
        public void Release(Vector2Int direction) => held.Remove(direction);
        public Vector2Int Consume(float now)
        {
            if (buffered != Vector2Int.zero && now <= expires)
            { var result = buffered; buffered = Vector2Int.zero; return result; }
            buffered = Vector2Int.zero;
            return held.Count == 0 ? Vector2Int.zero : held[held.Count - 1];
        }
        public void Clear() { held.Clear(); buffered = Vector2Int.zero; }
    }
}
