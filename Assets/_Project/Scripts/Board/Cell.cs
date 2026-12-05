using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Cell : MonoBehaviour
{
    [SerializeField] private Image background;
    [SerializeField] private TMP_Text coordText;   

    [Header("Colors")]
    [SerializeField] private Color normalColor = new Color(0.96f, 0.91f, 0.83f);
    [SerializeField] private Color highlightColor = new Color(0.55f, 0.85f, 0.55f);
    [SerializeField] private Color debugOccupiedColor = new Color(0.45f, 0.40f, 0.35f);

    public Vector2Int Coord { get; private set; }
    public RectTransform Rect { get; private set; }

    public BoardItem Item { get; set; }

    public bool DebugOccupied { get; private set; }

    public bool IsEmpty => Item == null && !DebugOccupied;

    public void Init(Vector2Int coord, float size)
    {
        Coord = coord;
        Rect = (RectTransform)transform;
        Rect.sizeDelta = new Vector2(size, size);
        name = $"Cell_{coord.x}_{coord.y}";

        if (coordText != null)
            coordText.text = $"{coord.x},{coord.y}";

        RefreshColor();
    }

    public void SetDebugOccupied(bool value)
    {
        DebugOccupied = value;
        RefreshColor();
    }

    public void SetHighlight(bool on)
    {
        background.color = on ? highlightColor : CurrentBaseColor();
    }

    private void RefreshColor() => background.color = CurrentBaseColor();

    private Color CurrentBaseColor() => DebugOccupied ? debugOccupiedColor : normalColor;
}