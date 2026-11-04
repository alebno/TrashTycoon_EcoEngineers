using UnityEngine;

public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private string itemName = "Residuo";
    [SerializeField] private int itemValue = 1;
    private bool isCollected = false;

private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.CompareTag("Player") && !isCollected)
    {
        isCollected = true;
        
        // Disparar sonido de recoleccion
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlaySfx(AudioManager.Instance.collectClip);
        }

        if (GameHUDManager.Instance != null)
        {
            GameHUDManager.Instance.AddCollectible(itemValue);
        }
        Destroy(gameObject);
    }
}

}