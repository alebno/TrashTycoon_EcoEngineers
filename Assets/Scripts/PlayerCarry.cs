using UnityEngine;

public class PlayerCarry : MonoBehaviour
{
    [Header("Visual de objeto cargado")]
    [SerializeField] private SpriteRenderer carryVisualRenderer;
    [SerializeField] private float carryVisualSize = 0.6f;

    public bool HasItem { get; private set; }
    public string CurrentName { get; private set; }
    public WasteCategory CurrentCategory { get; private set; }
    public string CurrentErrorHint { get; private set; }

    private int lastActionFrame = -1;

    private void Start()
    {
        ClearVisual();
    }

    public bool TryPickUp(string itemName, Sprite sprite, WasteCategory category, string errorHint)
    {
        if (HasItem || Time.frameCount == lastActionFrame) return false;

        lastActionFrame = Time.frameCount;
        HasItem = true;
        CurrentName = itemName;
        CurrentCategory = category;
        CurrentErrorHint = errorHint;

        if (carryVisualRenderer != null && sprite != null)
        {
            carryVisualRenderer.sprite = sprite;
            carryVisualRenderer.enabled = true;

            float maxDim = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            if (maxDim > 0f)
            {
                float s = carryVisualSize / maxDim;
                carryVisualRenderer.transform.localScale = new Vector3(s, s, 1f);
            }
        }

        return true;
    }

    public bool TryDeliver(out string itemName, out WasteCategory category, out string errorHint)
    {
        itemName = "";
        category = WasteCategory.Blanco;
        errorHint = "";

        if (!HasItem || Time.frameCount == lastActionFrame) return false;

        lastActionFrame = Time.frameCount;
        itemName = CurrentName;
        category = CurrentCategory;
        errorHint = CurrentErrorHint;

        HasItem = false;
        ClearVisual();
        return true;
    }

    private void ClearVisual()
    {
        if (carryVisualRenderer != null)
        {
            carryVisualRenderer.sprite = null;
            carryVisualRenderer.enabled = false;
        }
    }
}