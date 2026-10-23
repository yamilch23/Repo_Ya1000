using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class SceneFadeIn : MonoBehaviour
{
    [SerializeField] private float fadeDuration = 1.5f;
    private CanvasGroup canvasGroup;
    private float elapsedTime = 0f;
    private bool isFading = true;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.alpha = 1f; // Fuerza el negro total al cargar
    }

    private void Update()
    {
        if (!isFading) return;

        if (elapsedTime < fadeDuration)
        {
            elapsedTime += Time.deltaTime;
            // Interpolación directa frame a frame
            canvasGroup.alpha = Mathf.Clamp01(1f - (elapsedTime / fadeDuration));
        }
        else
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
            isFading = false; // Detiene el código de actualización
            Debug.Log("¡Fade In completado con éxito!");
        }
    }
}
