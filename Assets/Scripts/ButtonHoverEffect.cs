using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonHoverEffect : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Configuracion de Escala")]
    [SerializeField] private float hoverScale = 1.12f; // Crece un 12% al pasar el raton
    [SerializeField] private float smoothSpeed = 12f;  // Suavidad de la animacion

    private Vector3 originalScale;
    private Vector3 targetScale;

    private void Awake()
    {
        originalScale = transform.localScale;
        targetScale = originalScale;
    }

    private void Update()
    {
        // Transicion suave entre el tamaño normal y el grande
        transform.localScale = Vector3.Lerp(transform.localScale, targetScale, Time.unscaledDeltaTime * smoothSpeed);
    }

    // Cuando el cursor entra al boton
    public void OnPointerEnter(PointerEventData eventData)
    {
        targetScale = originalScale * hoverScale;
    }

    // Cuando el cursor sale del boton
    public void OnPointerExit(PointerEventData eventData)
    {
        targetScale = originalScale;
    }

    private void OnDisable()
    {
        // Restaura el tamaño original si el boton se desactiva
        transform.localScale = originalScale;
        targetScale = originalScale;
    }
}