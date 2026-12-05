using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "MergeRestaurant/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ChainData> chains = new List<ChainData>();

    private Dictionary<string, ItemData> lookup;

    private void OnEnable()
    {
        lookup = null; 
    }

    public void Build()
    {
        lookup = new Dictionary<string, ItemData>();

        foreach (ChainData chain in chains)
        {
            if (chain == null) continue;

            foreach (ItemData item in chain.items)
            {
                if (item == null) continue;

                if (!lookup.TryAdd(item.id, item))
                    Debug.LogWarning($"ItemDatabase: '{item.id}' id'si iki kez kullanılmış ({item.name}).");
            }
        }
    }

    public ItemData GetById(string id)
    {
        if (lookup == null) Build();
        lookup.TryGetValue(id, out ItemData item);
        return item;
    }
}