using System.Collections;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Jugadores")]
    public PlayerData[] players = new PlayerData[2];
    private int indexTurn;

    [Header("Rondas y Mundos")]
    public int totalRondas = 3;
    public GameObject[] mundos;      // Arrastra aquí tus fondos/escenarios
    private int currentRound;
    private int currentWorld;

    [Header("Referencias")]
    public Ray ray;
    public PowerUpSpawner powerUpSpawner;
    public FoodSpawner foodSpawner;

    [Header("Power-Ups Duración")]
    public float doblePuntosDuration = 10f;
    public float rayoAmpliadoDuration = 5f;

    [Header("Transiciones")]
    public float transitionHold = 0.3f; // tiempo que la pantalla se queda negra

    // Estado interno
    public bool InputLocked { get; private set; }
    private bool doublePoints;
    private Coroutine doublePointsCo;
    private Coroutine expandedRayCo;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Start()
    {
        players[0].name = "GATO"; players[0].score = 0;
        players[1].name = "RATÓN"; players[1].score = 0;

        currentRound = 0;
        currentWorld = 0;
        AplicarMundo(currentWorld);

        StartCoroutine(RutinaTurno(0, primeraVez: true));
    }

    // =========================
    // FLUJO DE TURNO CON FADE
    // =========================

    public void SiguienteTurno()
    {
        int siguiente = indexTurn + 1;

        if (siguiente < players.Length)
        {
            StartCoroutine(RutinaTurno(siguiente, primeraVez: false));
        }
        else
        {
            // Se acabaron los 2 turnos → nueva ronda
            StartCoroutine(RutinaRonda());
        }
    }

    IEnumerator RutinaTurno(int playerIndex, bool primeraVez)
    {
        InputLocked = true;
        TimerManager.Instance?.StopTimer();

        // Fade out
        if (!primeraVez && ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut();

        LimpiarComida();
        ResetPowerUps();
        indexTurn = playerIndex;

        // UI
        if (UIManager.Instance) UIManager.Instance.ActualizarTurno(players[playerIndex]);

        // Pequeña pausa con la pantalla negra
        yield return new WaitForSeconds(transitionHold);

        // Fade in
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn();

        // Empieza el turno
        powerUpSpawner?.ReiniciarSpawner();
        TimerManager.Instance?.StartTimer();
        InputLocked = false;
    }

    IEnumerator RutinaRonda()
    {
        InputLocked = true;
        TimerManager.Instance?.StopTimer();

        // Fade a negro
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeOut();

        LimpiarComida();
        ResetPowerUps();

        currentRound++;

        if (currentRound >= totalRondas)
        {
            TerminarPartida();
            yield break;
        }

        // Cambia de mundo
        currentWorld = (currentWorld + 1) % Mathf.Max(1, mundos.Length);
        AplicarMundo(currentWorld);

        // Pausa en negro
        yield return new WaitForSeconds(transitionHold);

        // Fade in y empieza la siguiente ronda con GATO
        if (ScreenFader.Instance != null)
            yield return ScreenFader.Instance.FadeIn();

        StartCoroutine(RutinaTurno(0, primeraVez: true));
    }

    void AplicarMundo(int index)
    {
        if (mundos == null || mundos.Length == 0) return;

        for (int i = 0; i < mundos.Length; i++)
            if (mundos[i]) mundos[i].SetActive(i == index);
    }

    // =========================
    // PUNTUACIÓN
    // =========================

    public void SumarPuntos(int puntos)
    {
        if (InputLocked) return;

        if (doublePoints) puntos *= 2;
        players[indexTurn].score += puntos;

        if (UIManager.Instance) UIManager.Instance.ActualizarPuntaje(players[indexTurn].score);
    }

    // =========================
    // POWER-UPS
    // =========================

    public void ActivarPowerUp(PowerUpType type)
    {
        if (InputLocked) return;

        switch (type)
        {
            case PowerUpType.RayoAmpliado: ActivarRayoAmpliado(); break;
            case PowerUpType.DoblePuntos: ActivarDoblePuntos(); break;
        }
    }

    void ActivarRayoAmpliado()
    {
        if (expandedRayCo != null) StopCoroutine(expandedRayCo);
        expandedRayCo = StartCoroutine(RayoAmpliado());
    }

    void ActivarDoblePuntos()
    {
        if (doublePointsCo != null) StopCoroutine(doublePointsCo);
        doublePointsCo = StartCoroutine(DoblePuntos());
    }

    IEnumerator DoblePuntos()
    {
        doublePoints = true;
        yield return new WaitForSeconds(doblePuntosDuration);
        doublePoints = false;
        doublePointsCo = null;
    }

    IEnumerator RayoAmpliado()
    {
        ray?.SetExpanded(true);
        yield return new WaitForSeconds(rayoAmpliadoDuration);
        ray?.SetExpanded(false);
        expandedRayCo = null;
    }

    void ResetPowerUps()
    {
        if (doublePointsCo != null) { StopCoroutine(doublePointsCo); doublePointsCo = null; }
        if (expandedRayCo != null) { StopCoroutine(expandedRayCo); expandedRayCo = null; }

        doublePoints = false;
        ray?.SetExpanded(false);
    }

    // =========================
    // FINAL
    // =========================

    void TerminarPartida()
    {
        powerUpSpawner?.DetenerSpawner();
        TimerManager.Instance?.StopTimer();
        LimpiarComida();
        ResetPowerUps();

        InputLocked = true;

        Debug.Log($"¡Fin! GATO: {players[0].score} | RATÓN: {players[1].score}");
    }

    void LimpiarComida()
    {
        foreach (var food in GameObject.FindGameObjectsWithTag("Food"))
            Destroy(food);
    }
}