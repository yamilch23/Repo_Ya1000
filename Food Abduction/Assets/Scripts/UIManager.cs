using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Textos")]
    public TextMeshProUGUI textoNombreTurno;
    public TextMeshProUGUI textoPuntaje;
    public TextMeshProUGUI textoTiempo;

    [Header("Sliders")]
    public Slider barraRecarga;      // Rayo
    public Slider barraLanzamiento;  // FoodSpawner

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    public void ActualizarTurno(PlayerData p)
    {
        textoNombreTurno.text = "TURNO: " + p.name;
        ActualizarPuntaje(p.score);
    }

    public void ActualizarPuntaje(int puntos)
    {
        textoPuntaje.text = "PUNTOS " + puntos;
    }

    public void ActualizarTiempo(float t)
    {
        int min = Mathf.FloorToInt(t / 60);
        int seg = Mathf.FloorToInt(t % 60);
        textoTiempo.text = $"{min:00}:{seg:00}";
    }

    public void SetBarraRecarga(float v) { if (barraRecarga) barraRecarga.value = v; }
    public void SetBarraLanzamiento(float v) { if (barraLanzamiento) barraLanzamiento.value = v; }
}