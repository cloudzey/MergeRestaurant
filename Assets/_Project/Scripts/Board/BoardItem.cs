using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class BoardItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
{
    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text levelText; 
    [SerializeField] private GameObject crown;

    [Header("Feel")]
    [SerializeField] private float dragScale = 1.1f;
    [SerializeField] private float moveDuration = 0.15f;

    public ItemData Data { get; private set; }
    public Cell Cell { get; private set; }
    public RectTransform Rect { get; private set; }
    public bool IsDragging { get; private set; }

    private BoardManager board;
    private CanvasGroup canvasGroup;
    private Camera uiCamera;
    private Vector2 dragOffset;

    public void Setup(ItemData data, Cell cell, BoardManager boardManager)
    {
        board = boardManager;
        Data = data;
        Rect = (RectTransform)transform;
        canvasGroup = GetComponent<CanvasGroup>();

        Rect.sizeDelta = Vector2.one * (board.CellSize - 16f);

        icon.sprite = data.icon;
        icon.color = data.chain != null ? data.chain.debugColor : Color.white;
        if (levelText != null)
            levelText.text = data is GeneratorData ? $"G{data.level}" : data.level.ToString();
            if (crown != null) crown.SetActive(data.IsMaxLevel);

        name = $"Item_{data.id}";
        PlaceInCell(cell, animate: false);
    }

    public void PlaceInCell(Cell target, bool animate)
    {
        if (Cell != null && Cell.Item == this)
            Cell.Item = null;

        Cell = target;
        Cell.Item = this;

        Vector2 pos = board.CoordToLocal(target.Coord);
        Rect.DOKill();

        if (animate)
            Rect.DOAnchorPos(pos, moveDuration).SetEase(Ease.OutQuad);
        else
            Rect.anchoredPosition = pos;
    }

    public void ReturnToCell() => PlaceInCell(Cell, animate: true);

    public void PlayMergePop()
    {
        Rect.localScale = Vector3.one * 0.6f;
        Rect.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
    }

    public void PlayFlyFrom(Vector2 fromLocalPos)
    {
        Vector2 to = Rect.anchoredPosition;

        Rect.DOKill();
        Rect.anchoredPosition = fromLocalPos;
        Rect.localScale = Vector3.one * 0.5f;

        Rect.DOAnchorPos(to, 0.25f).SetEase(Ease.OutQuad);
        Rect.DOScale(1f, 0.25f).SetEase(Ease.OutBack);
    }

    public void PlayTapPunch()
    {
        Rect.DOComplete();
        Rect.DOPunchScale(Vector3.one * 0.12f, 0.2f, 6);
    }

    public void PlayShake()
    {
        Rect.DOComplete();
        Rect.DOShakeAnchorPos(0.3f, 12f, 20);
    }

    public void OnPointerClick(PointerEventData e)
    {
        if (e.dragging || IsDragging) return;

        if (Data is GeneratorData generator)
            board.TapGenerator(this, generator);
    }

    public void OnBeginDrag(PointerEventData e)
    {
        IsDragging = true;
        uiCamera = e.pressEventCamera;

        Rect.DOKill();
        Rect.SetAsLastSibling();            
        canvasGroup.blocksRaycasts = false;   
        Rect.DOScale(dragScale, 0.1f);

        if (ScreenToItemLayer(e.position, out Vector2 local))
            dragOffset = Rect.anchoredPosition - local;
    }

    public void OnDrag(PointerEventData e)
    {
        if (ScreenToItemLayer(e.position, out Vector2 local))
            Rect.anchoredPosition = local + dragOffset;

        board.SetHoverCell(board.GetCellAtScreenPoint(e.position, uiCamera), this);
    }

    public void OnEndDrag(PointerEventData e)
    {
        IsDragging = false;
        canvasGroup.blocksRaycasts = true;
        Rect.DOScale(1f, 0.1f);

        board.SetHoverCell(null, this);
        Cell target = board.GetCellAtScreenPoint(e.position, uiCamera);
        board.HandleDrop(this, target);
    }

    private bool ScreenToItemLayer(Vector2 screenPos, out Vector2 local) =>
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            board.ItemLayer, screenPos, uiCamera, out local);

    private void OnDestroy()
    {
        if (Rect != null)
        {
            Rect.DOKill();
            transform.DOKill();
        }
    }
}