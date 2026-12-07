using UnityEngine;

public class DebugSpawner : MonoBehaviour
{
    [SerializeField] private BoardManager board;

    [Header("Generator")]
    [SerializeField] private ItemData starterGenerator;
    [SerializeField] private Vector2Int generatorCell = new Vector2Int(3, 4);

    [Header("Random items")]
    [SerializeField] private ChainData chain;
    [SerializeField, Range(0, 63)] private int count = 6;
    [SerializeField, Range(1, 14)] private int minLevel = 1;
    [SerializeField, Range(1, 14)] private int maxLevel = 2;

    private void Start()
    {
        if (starterGenerator != null)
            board.SpawnItem(starterGenerator, board.GetCell(generatorCell));

        if (chain == null || count == 0) return;

        var empties = board.GetEmptyCells();
        int max = Mathf.Min(maxLevel, chain.Count);
        int min = Mathf.Clamp(minLevel, 1, max);

        for (int i = 0; i < count && empties.Count > 0; i++)
        {
            int index = Random.Range(0, empties.Count);
            Cell cell = empties[index];
            empties.RemoveAt(index);

            board.SpawnItem(chain.GetItem(Random.Range(min, max + 1)), cell);
        }
    }
}