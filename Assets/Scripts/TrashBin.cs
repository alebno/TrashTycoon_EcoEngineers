using UnityEngine;

public class TrashBin : MonoBehaviour
{
    [Header("Color de esta Caneca")]
    [SerializeField] private WasteCategory binCategory;
    [SerializeField] private GameObject promptE;

    private PlayerCarry playerInRange;

    private void Start()
    {
        if (promptE != null) promptE.SetActive(false);
    }

    private void Update()
    {
        if (Level2Manager.Instance != null && Level2Manager.Instance.IsGameEnded)
        {
            if (promptE != null) promptE.SetActive(false);
            return;
        }

        if (playerInRange != null)
        {
            // Enciende la tecla E solo si Mani lleva algo en las manos
            if (promptE != null) promptE.SetActive(playerInRange.HasItem);

            // Botar con la tecla E
            if (playerInRange.HasItem && Input.GetKeyDown(KeyCode.E))
            {
                if (playerInRange.TryDeliver(out string itemName, out WasteCategory itemCat, out string errorHint))
                {
                    bool isCorrect = (itemCat == binCategory);
                    if (Level2Manager.Instance != null)
                    {
                        Level2Manager.Instance.EvaluateDelivery(isCorrect, itemName, itemCat, errorHint);
                    }
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = other.GetComponent<PlayerCarry>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = null;
            if (promptE != null) promptE.SetActive(false);
        }
    }
}