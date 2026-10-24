using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class ResultsManager : MonoBehaviour
{
    [Header("Puntajes (Textos 'Numero' y 'numeros')")]
    public TextMeshProUGUI textoPuntajeGato;
    public TextMeshProUGUI textoPuntajeRaton;

    [Header("Texto Central (TXT WINNER)")]
    public TextMeshProUGUI textoCentral;

    [Header("Personajes (GatoNoNave y RatonNoNave)")]
    public GameObject objGato;
    public GameObject objRaton;

    [Header("Animadores")]
    public Animator animatorGato;
    public Animator animatorRaton;

    [Header("Fade Out Final")]
    public CanvasGroup pantallaNegraFadeOut;
    public float duracionFadeOut = 1f;

    [Header("Configuración de Tiempos")]
    public float tiempoEsperaInicial = 2f;
    public float duracionConteo = 2f;
    public float tiempoEsperaFinal = 5f;
    public string escenaMenu = "MenuPrincipal"; // <-- CORREGIDO AQUÍ

    private int puntosGato, puntosRaton;

    void Start()
    {
        // 1. Inicializamos los textos en 0 para que no se vea el 99999
        if (textoPuntajeGato != null) textoPuntajeGato.text = "0";
        if (textoPuntajeRaton != null) textoPuntajeRaton.text = "0";

        // 2. Obtenemos los puntos reales
        puntosGato = GameData.Instance.puntajeGato;
        puntosRaton = GameData.Instance.puntajeRaton;

        // 3. Ocultamos a los personajes y el texto central al inicio
        if (objGato != null) objGato.SetActive(false);
        if (objRaton != null) objRaton.SetActive(false);
        if (textoCentral != null) textoCentral.gameObject.SetActive(false);

        // 4. Preparamos el Fade Out (transparente al inicio)
        if (pantallaNegraFadeOut != null)
        {
            pantallaNegraFadeOut.gameObject.SetActive(true);
            pantallaNegraFadeOut.alpha = 0f;
            pantallaNegraFadeOut.blocksRaycasts = false;
        }

        // 5. Empezamos la secuencia
        StartCoroutine(SecuenciaResultados());
    }

    IEnumerator SecuenciaResultados()
    {
        // FASE 0: Esperar a que termine el Fade In de la escena
        yield return new WaitForSeconds(tiempoEsperaInicial);

        // FASE 1: Conteo de puntos
        float t = 0f;
        while (t < duracionConteo)
        {
            t += Time.deltaTime;
            float progreso = t / duracionConteo;

            textoPuntajeGato.text = Mathf.RoundToInt(Mathf.Lerp(0, puntosGato, progreso)).ToString();
            textoPuntajeRaton.text = Mathf.RoundToInt(Mathf.Lerp(0, puntosRaton, progreso)).ToString();
            yield return null;
        }
        textoPuntajeGato.text = puntosGato.ToString();
        textoPuntajeRaton.text = puntosRaton.ToString();

        yield return new WaitForSeconds(0.5f);

        // FASE 2: Evaluar ganador
        if (puntosGato > puntosRaton)
            MostrarTextoCentral("¡GANA EL GATO!", Color.red);
        else if (puntosRaton > puntosGato)
            MostrarTextoCentral("¡GANA EL RATÓN!", Color.green);
        else
            MostrarTextoCentral("¡EMPATE!", Color.gray);

        // Hacemos que aparezcan los personajes
        yield return StartCoroutine(AparecerPersonajes());
        yield return new WaitForSeconds(0.2f);

        // FASE 3: Reproducir animaciones
        if (puntosGato > puntosRaton)
        {
            if (animatorGato != null) animatorGato.Play("gatoVictoriaIntro");
            if (animatorRaton != null) animatorRaton.Play("ratonDerrotaIntro");
        }
        else if (puntosRaton > puntosGato)
        {
            if (animatorRaton != null) animatorRaton.Play("ratonVictoriaIntro");
            if (animatorGato != null) animatorGato.Play("gatoDerrotaIntro");
        }
        else
        {
            if (animatorGato != null) animatorGato.Play("gatoDerrotaIntro");
            if (animatorRaton != null) animatorRaton.Play("ratonDerrotaIntro");
        }

        // FASE 4: Esperar, hacer Fade Out y reiniciar
        yield return new WaitForSeconds(tiempoEsperaFinal);

        yield return StartCoroutine(EjecutarFadeOut());

        if (GameData.Instance != null) GameData.Instance.ReiniciarPartida();

        // Cargamos la escena
        SceneManager.LoadScene(escenaMenu);
    }

    void MostrarTextoCentral(string texto, Color color)
    {
        if (textoCentral != null)
        {
            textoCentral.gameObject.SetActive(true);
            textoCentral.text = texto;
            textoCentral.color = color;
        }
    }

    IEnumerator AparecerPersonajes()
    {
        if (objGato != null) objGato.SetActive(true);
        if (objRaton != null) objRaton.SetActive(true);

        // Forzamos la animación normal mientras aparecen
        if (animatorGato != null) animatorGato.Play("normal");
        if (animatorRaton != null) animatorRaton.Play("Ratonnormal");

        Vector3 escalaGatoOriginal = objGato.transform.localScale;
        Vector3 escalaRatonOriginal = objRaton.transform.localScale;

        objGato.transform.localScale = Vector3.zero;
        objRaton.transform.localScale = Vector3.zero;

        float t = 0f;
        float duracion = 0.3f;

        while (t < duracion)
        {
            t += Time.deltaTime;
            float progreso = Mathf.Sin((t / duracion) * Mathf.PI * 0.5f);

            objGato.transform.localScale = Vector3.Lerp(Vector3.zero, escalaGatoOriginal, progreso);
            objRaton.transform.localScale = Vector3.Lerp(Vector3.zero, escalaRatonOriginal, progreso);
            yield return null;
        }

        objGato.transform.localScale = escalaGatoOriginal;
        objRaton.transform.localScale = escalaRatonOriginal;
    }

    IEnumerator EjecutarFadeOut()
    {
        if (pantallaNegraFadeOut == null) yield break;

        pantallaNegraFadeOut.blocksRaycasts = true;
        float t = 0f;

        while (t < duracionFadeOut)
        {
            t += Time.deltaTime;
            pantallaNegraFadeOut.alpha = Mathf.Lerp(0f, 1f, t / duracionFadeOut);
            yield return null;
        }

        pantallaNegraFadeOut.alpha = 1f;
    }
}   