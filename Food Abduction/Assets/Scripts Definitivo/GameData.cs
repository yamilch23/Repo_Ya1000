using UnityEngine;

public class GameData : MonoBehaviour
{
    public static GameData Instance;

    [Header("Puntajes")]
    public int puntajeGato = 0;
    public int puntajeRaton = 0;

    [Header("Turno y mundo")]
    public int turnoActual = 0; // 0 = Gato, 1 = Ratón
    public int mundoActual = 0; // 0 = Marte, 1 = Luna, 2 = Venus

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void ReiniciarPartida()
    {
        puntajeGato = 0;
        puntajeRaton = 0;
        turnoActual = 0;
        mundoActual = 0;
    }

    public void SumarPuntos(bool esGato, int puntos)
    {
        if (esGato)
            puntajeGato += puntos;
        else
            puntajeRaton += puntos;
    }
}