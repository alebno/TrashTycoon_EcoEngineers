using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraAspectRatio : MonoBehaviour
{
    [SerializeField] private float targetAspect = 16f / 9f;

    private Camera cam;

    void Awake()
    {
        cam = GetComponent<Camera>();
        UpdateAspectRatio();
    }

    void Update()
    {
        UpdateAspectRatio();
    }

    void UpdateAspectRatio()
    {
        float windowAspect = (float)Screen.width / Screen.height;
        float scaleHeight = windowAspect / targetAspect;

        if (scaleHeight < 1f)
        {
            // Pantalla más estrecha: bandas arriba y abajo
            float height = scaleHeight;

            cam.rect = new Rect(
                0f,
                (1f - height) / 2f,
                1f,
                height
            );
        }
        else
        {
            // Pantalla más ancha: bandas a los lados
            float width = 1f / scaleHeight;

            cam.rect = new Rect(
                (1f - width) / 2f,
                0f,
                width,
                1f
            );
        }

        cam.backgroundColor = Color.black;
    }
}