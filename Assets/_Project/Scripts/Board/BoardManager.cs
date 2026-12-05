using System.Collections.Generic;
using UnityEngine;

public class BoardManager : MonoBehaviour
{
    public const int Width = 7;
    public const int Height = 9;

    [Header("References")]
    [SerializeField] private Cell cellPrefab;
    [SerializeField] private RectTransform cellLayer;
    [SerializeField] private RectTransform itemLayer;

    [Header("Layout")]
    [SerializeField] private float cellSize = 140f;
    [SerializeField] private float spacing = 6f;

    private Cell[,] cells;
    private Vector2 origin;  
    private float step;       

    public RectTransform ItemLayer => itemLayer;
    public float CellSize => cellSize;

    private void Awake()
    {
        BuildGrid();
    }

    private void BuildGrid()
    {
        cells = new Cell[Width, Height];
        step = cellSize + spacing;

        origin = new Vector2(
            -(Width - 1) * step / 2f,
            -(Height - 1) * step / 2f);

        for (int x = 0; x < Width; x++)
        {
            for (int y = 0; y < Height; y++)
            {
                Cell cell = Instantiate(cellPrefab, cellLayer);
                cell.Init(new Vector2Int(x, y), cellSize);
                cell.Rect.anchoredPosition = CoordToLocal(new Vector2Int(x, y));
                cells[x, y] = cell;
            }
        }
    }

    public bool IsInside(Vector2Int c) =>
        c.x >= 0 && c.x < Width && c.y >= 0 && c.y < Height;

    public Cell GetCell(Vector2Int c) => IsInside(c) ? cells[c.x, c.y] : null;

    public Vector2 CoordToLocal(Vector2Int c) => origin + new Vector2(c.x * step, c.y * step);

    public Cell GetCellAtScreenPoint(Vector2 screenPos, Camera uiCamera)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                cellLayer, screenPos, uiCamera, out Vector2 local))
            return null;

        Vector2 rel = (local - origin) / step;
        Vector2Int coord = new Vector2Int(Mathf.RoundToInt(rel.x), Mathf.RoundToInt(rel.y));
        return GetCell(coord);
    }

    public List<Cell> GetEmptyCells()
    {
        var result = new List<Cell>();
        foreach (Cell cell in cells)
            if (cell.IsEmpty) result.Add(cell);
        return result;
    }

    public Cell FindNearestEmptyCell(Vector2Int from)
    {
        Cell best = null;
        float bestDist = float.MaxValue;

        foreach (Cell cell in cells)
        {
            if (!cell.IsEmpty) continue;

            float d = (cell.Coord - from).sqrMagnitude;
            if (d < bestDist)
            {
                bestDist = d;
                best = cell;
            }
        }

        return best;
    }

    public IEnumerable<Cell> AllCells()
    {
        foreach (Cell cell in cells) yield return cell;
    }
}