using System;
using System.Collections.Generic;
using UnityEngine;

namespace NeoLife.World
{
    [Serializable]
    public sealed class NeoLifeFishCollectionEntry
    {
        public string fishId;
        public int count;
        public float largestSize;
    }

    [Serializable]
    internal sealed class NeoLifeFishCollectionSave
    {
        public List<NeoLifeFishCollectionEntry> entries = new List<NeoLifeFishCollectionEntry>();
    }

    public sealed class NeoLifeAquariumCollection : MonoBehaviour
    {
        private const string SaveKey = "NEOLIFE_AQUARIUM_V1";
        [SerializeField] private bool loadOnStart = true;
        private readonly Dictionary<string, NeoLifeFishCollectionEntry> entries =
            new Dictionary<string, NeoLifeFishCollectionEntry>();

        public event Action CollectionChanged;

        private void Start()
        {
            if (loadOnStart) Load();
        }

        public int GetCount(string fishId)
        {
            return !string.IsNullOrEmpty(fishId) && entries.TryGetValue(fishId, out var entry) ? entry.count : 0;
        }

        public void AddCatch(NeoLifeFishDefinition fish, float size)
        {
            if (fish == null || string.IsNullOrWhiteSpace(fish.FishId)) return;
            if (!entries.TryGetValue(fish.FishId, out var entry))
            {
                entry = new NeoLifeFishCollectionEntry { fishId = fish.FishId };
                entries.Add(fish.FishId, entry);
            }
            entry.count++;
            entry.largestSize = Mathf.Max(entry.largestSize, size);
            Save();
            CollectionChanged?.Invoke();
        }

        public List<NeoLifeFishCollectionEntry> GetEntries()
        {
            return new List<NeoLifeFishCollectionEntry>(entries.Values);
        }

        public void Save()
        {
            var save = new NeoLifeFishCollectionSave();
            save.entries.AddRange(entries.Values);
            PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(save));
            PlayerPrefs.Save();
        }

        public void Load()
        {
            entries.Clear();
            if (!PlayerPrefs.HasKey(SaveKey)) return;
            var save = JsonUtility.FromJson<NeoLifeFishCollectionSave>(PlayerPrefs.GetString(SaveKey));
            if (save?.entries == null) return;
            foreach (var entry in save.entries)
                if (entry != null && !string.IsNullOrWhiteSpace(entry.fishId))
                    entries[entry.fishId] = entry;
            CollectionChanged?.Invoke();
        }
    }
}
