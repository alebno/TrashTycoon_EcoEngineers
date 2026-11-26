using UnityEngine;

[System.Serializable]
public struct WasteOption
{
    public string itemName;
    public Sprite sprite;
    public WasteCategory category;
    [TextArea(2, 3)] public string errorHint;
}

public class ConveyorSpawner : MonoBehaviour
{
    [Header("Configuracion de Banda")]
    [SerializeField] private ConveyorItem wastePrefab;
    [SerializeField] private Transform spawnPoint; // Punto_Inicio
    [SerializeField] private Transform endPoint;   // Punto_Fin
    [SerializeField] private float beltSpeed = 1.3f;
    [SerializeField] private float spawnInterval = 4.5f;

    [Header("Lista de Residuos (8)")]
    [SerializeField] private WasteOption[] wasteOptions;

    private float timer = 1.0f; // El primero sale rápido

    private void Update()
    {
        if (Level2Manager.Instance != null && Level2Manager.Instance.IsGameEnded) return;
        if (wastePrefab == null || spawnPoint == null || endPoint == null || wasteOptions == null || wasteOptions.Length == 0) return;

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnRandomWaste();
            timer = spawnInterval;
        }
    }

    private void SpawnRandomWaste()
    {
        WasteOption chosen = wasteOptions[Random.Range(0, wasteOptions.Length)];
        ConveyorItem newItem = Instantiate(wastePrefab, spawnPoint.position, Quaternion.identity);
        newItem.Init(chosen.itemName, chosen.sprite, chosen.category, chosen.errorHint, beltSpeed, endPoint.position.x);
    }
}