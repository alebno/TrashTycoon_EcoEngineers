using UnityEngine;
using TMPro;

public class ConveyorItem : MonoBehaviour
{
    [Header("Configuracion Visual")]
    [SerializeField] private SpriteRenderer visualRenderer;
    [SerializeField] private TMP_Text labelText;
    [SerializeField] private float targetWorldSize = 0.65f;

    private string itemName;
    private Sprite itemSprite;
    private WasteCategory category;
    private string errorHint;
    private float moveSpeed;
    private float endX;

    private PlayerCarry playerInRange;

    public void Init(string name, Sprite sprite, WasteCategory cat, string hint, float speed, float beltEndX)
    {
        itemName = name;
        itemSprite = sprite;
        category = cat;
        errorHint = hint;
        moveSpeed = speed;
        endX = beltEndX;

        if (labelText != null) labelText.text = name;

        if (visualRenderer != null && sprite != null)
        {
            visualRenderer.sprite = sprite;
            float maxDim = Mathf.Max(sprite.bounds.size.x, sprite.bounds.size.y);
            if (maxDim > 0f)
            {
                float s = targetWorldSize / maxDim;
                visualRenderer.transform.localScale = new Vector3(s, s, 1f);
            }
        }
    }

    private void Update()
    {
        if (Level2Manager.Instance != null && Level2Manager.Instance.IsGameEnded) return;

        // Mover residuo hacia la derecha por la banda
        transform.Translate(Vector3.right * moveSpeed * Time.deltaTime);

        // Recoger con la tecla E
        if (playerInRange != null && !playerInRange.HasItem && Input.GetKeyDown(KeyCode.E))
        {
            if (playerInRange.TryPickUp(itemName, itemSprite, category, errorHint))
            {
                if (AudioManager.Instance != null && AudioManager.Instance.collectClip != null)
                    AudioManager.Instance.PlaySfx(AudioManager.Instance.collectClip);

                Destroy(gameObject);
                return;
            }
        }

        // Si llega al final sin ser recogido
        if (transform.position.x >= endX)
        {
            if (Level2Manager.Instance != null)
                Level2Manager.Instance.OnItemMissed(itemName, category);

            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = other.GetComponent<PlayerCarry>();
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player")) playerInRange = null;
    }
}
