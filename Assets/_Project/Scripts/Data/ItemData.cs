using UnityEngine;

[CreateAssetMenu(fileName = "Item_", menuName = "MergeRestaurant/Item Data")]
public class ItemData : ScriptableObject
{
    [Header("Identity")]
    public string id;               
    public string displayName;
    public Sprite icon;

    [Header("Chain")]
    public ChainData chain;         
    public int level = 1;           
    public ItemData next;           

    [Header("Economy")]
    public int sellPrice = 1;

    public bool IsMaxLevel => next == null;
}