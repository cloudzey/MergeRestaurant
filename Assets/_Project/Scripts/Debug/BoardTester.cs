using UnityEngine;

public class BoardTester : MonoBehaviour
{
    [SerializeField] private BoardManager board;
    [SerializeField] private Vector2Int searchFrom = new Vector2Int(3, 4);
    [SerializeField, Range(0, 63)] private int occupyCount = 20;

    private Cell lastHighlighted;

    [ContextMenu("1) Rastgele hücreleri doldur")]
    private void RandomOccupy()
    {
        ClearAll();
        var empties = board.GetEmptyCells();

        for (int i = 0; i < occupyCount && empties.Count > 0; i++)
        {
            int index = Random.Range(0, empties.Count);
            empties[index].SetDebugOccupied(true);
            empties.RemoveAt(index);
        }

        Debug.Log($"{occupyCount} hücre dolduruldu. Boş hücre: {board.GetEmptyCells().Count}");
    }

    [ContextMenu("2) En yakın boş hücreyi bul")]
    private void FindNearest()
    {
        if (lastHighlighted != null) lastHighlighted.SetHighlight(false);

        Cell cell = board.FindNearestEmptyCell(searchFrom);
        if (cell == null)
        {
            Debug.Log("Board dolu!");
            return;
        }

        cell.SetHighlight(true);
        lastHighlighted = cell;
        Debug.Log($"{searchFrom} noktasına en yakın boş hücre: {cell.Coord}");
    }

    [ContextMenu("3) Temizle")]
    private void ClearAll()
    {
        foreach (Cell cell in board.AllCells())
        {
            cell.SetDebugOccupied(false);
            cell.SetHighlight(false);
        }
        lastHighlighted = null;
    }
}