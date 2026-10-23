
using UnityEngine;
using System.Collections;

public class TransicionNiveles : MonoBehaviour
{
    public CanvasGroup pantallaNegra;
    public float duracion = 2f;

    private void Start()
    {
        if (pantallaNegra == null)
        {
            Debug.LogError("Asigna PantallaNegra en el Inspector.");
            return;
        }

        pantallaNegra.gameObject.SetActive(true);
        pantallaNegra.alpha = 1f;
        pantallaNegra.blocksRaycasts = true;

        StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float tiempo = 0f;

        while (tiempo < duracion)
        {
            tiempo += Time.unscaledDeltaTime;
            pantallaNegra.alpha = 1f - Mathf.Clamp01(tiempo / duracion);
            yield return null;
        }

        pantallaNegra.alpha = 0f;
        pantallaNegra.blocksRaycasts = false;
    }
}
