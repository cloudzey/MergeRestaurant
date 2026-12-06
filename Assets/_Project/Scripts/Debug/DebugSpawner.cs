using UnityEngine;

public class DebugSpawner : MonoBehaviour
{
    [SerializeField] private BoardManager board;
    [SerializeField] private ChainData chain;
    [SerializeField, Range(1, 63)] private int count = 8;
    [SerializeField, Range(1, 14)] private int maxLevel = 3;

    private void Start()
    {
        var empties = board.GetEmptyCells();

        for (int i = 0; i < count && empties.Count > 0; i++)
        {
            int index = Random.Range(0, empties.Count);
            Cell cell = empties[index];
            empties.RemoveAt(index);

            int level = Random.Range(1, Mathf.Min(maxLevel, chain.Count) + 1);
            board.SpawnItem(chain.GetItem(level), cell);
        }
    }
}