using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance; // <-- AÑADIDO

    [Header("Textos")]
    public TextMeshProUGUI textoTurno;
    public TextMeshProUGUI textoPuntos;
    public TextMeshProUGUI textoTiempo;

    [Header("Sliders")]
    public Slider sliderCooldownRayo;
    public Slider sliderCooldownComida;

    void Awake() // <-- AÑADIDO
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void ActualizarTurnoUI(string nombreTurno, int puntos)
    {
        if (textoTurno != null) textoTurno.text = "TURNO: " + nombreTurno;
        if (textoPuntos != null) textoPuntos.text = "PUNTOS: " + puntos;
    }

    public void ActualizarPuntajeUI(int puntos)
    {
        if (textoPuntos != null) textoPuntos.text = "PUNTOS: " + puntos;
    }

    public void ActualizarTiempo(float tiempo)
    {
        if (textoTiempo != null)
        {
            int segundos = Mathf.CeilToInt(tiempo);
            textoTiempo.text = "00:" + segundos.ToString("00");
        }
    }

    public void ActualizarCooldownRayo(float valor)
    {
        if (sliderCooldownRayo != null) sliderCooldownRayo.value = valor;
    }

    public void ActualizarCooldownComida(float valor)
    {
        if (sliderCooldownComida != null) sliderCooldownComida.value = valor;
    }
}