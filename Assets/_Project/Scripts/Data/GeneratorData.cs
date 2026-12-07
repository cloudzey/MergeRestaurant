using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct DropEntry
{
    public ItemData item;
    [Min(0)] public int weight;
}

[CreateAssetMenu(fileName = "Gen_", menuName = "MergeRestaurant/Generator Data")]
public class GeneratorData : ItemData
{
    [Header("Generator")]
    [Min(0)] public int energyCost = 1;
    public List<DropEntry> drops = new List<DropEntry>();

    public ItemData RollDrop()
    {
        return RollDrop(UnityEngine.Random.value);
    }

    public ItemData RollDrop(float roll)
    {
        int total = 0;
        foreach (DropEntry d in drops)
            if (d.item != null) total += d.weight;

        if (total <= 0) return null;

        float target = Mathf.Clamp01(roll) * total;
        foreach (DropEntry d in drops)
        {
            if (d.item == null || d.weight <= 0) continue;
            if (target < d.weight) return d.item;
            target -= d.weight;
        }

        for (int i = drops.Count - 1; i >= 0; i--)
            if (drops[i].item != null && drops[i].weight > 0) return drops[i].item;

        return null;
    }
}