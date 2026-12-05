using System.Collections.Generic;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "Chain_", menuName = "MergeRestaurant/Chain Data")]
public class ChainData : ScriptableObject
{
    [Tooltip("ID ön eki, sadece küçük harf ve İngilizce karakter. Örn: fruit")]
    public string chainKey;
    public string chainName;
    public Color debugColor = Color.white;

    [Tooltip("Level sırasıyla: 0. eleman = Lv1")]
    public List<ItemData> items = new List<ItemData>();

    public int Count => items.Count;

    public ItemData GetItem(int level)
    {
        if (level < 1 || level > items.Count) return null;
        return items[level - 1];
    }

#if UNITY_EDITOR
    [ContextMenu("Link Items (id, level, next, chain)")]
    private void LinkItems()
    {
        for (int i = 0; i < items.Count; i++)
        {
            ItemData item = items[i];
            if (item == null)
            {
                Debug.LogError($"{name}: {i}. eleman boş!");
                continue;
            }

            item.chain = this;
            item.level = i + 1;
            item.id = $"{chainKey}_{item.level:00}";
            item.next = (i < items.Count - 1) ? items[i + 1] : null;
            item.sellPrice = item.level * item.level; 
            EditorUtility.SetDirty(item);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"{name}: {items.Count} item bağlandı.");
    }
#endif
}