using System;
using System.Collections.Generic;

namespace BeyondTheSilence.Player
{
    public sealed class QuestInventory
    {
        private readonly Dictionary<string, string> items = new(StringComparer.Ordinal);
        public int Count => items.Count;
        public bool Contains(string id) => id != null && items.ContainsKey(id);
        public bool Collect(string id, string label) =>
            !string.IsNullOrWhiteSpace(id) && id == id.Trim() && !string.IsNullOrWhiteSpace(label)
            && items.TryAdd(id, label);

        public string Listing() => items.Count == 0 ? "Empty" : string.Join("\n", items.Values);
    }
}
