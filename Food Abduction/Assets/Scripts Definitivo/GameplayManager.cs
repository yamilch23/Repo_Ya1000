using UnityEngine;
using UnityEngine.SceneManagement;

public class GameplayManager : MonoBehaviour
{
    public static GameplayManager Instance;

    [Header("Configuración del Mundo")]
    public string nombreSiguienteEscena;
    public float tiempoPorTurno = 30f;

    [Header("Prefabs de personajes")]
    public GameObject prefabGato;
    public GameObject prefabRaton;

    [Header("Spawn del personaje")]
    public Transform puntoSpawnPersonaje;

    [Header("Referencias de la escena")]
    public FoodSpawner foodSpawner;
    public PowerUpSpawner powerUpSpawner;
    public UIManager uiManager;

    private GameObject personajeActual;
    public Ray rayoActual;

    public bool InputLocked { get; private set; }

    private float tiempoRestante;
    private bool jugando;
    private bool esTurnoGato;
    private int multiplicadorPuntos = 1;
    private Coroutine rutinaDoblePuntos;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        if (GameData.Instance == null)
        {
            Debug.LogError("No existe GameData en la escena inicial.");
            return;
        }

        esTurnoGato = GameData.Instance.turnoActual == 0;
        IniciarTurno();
    }

    void Update()
    {
        if (!jugando || InputLocked) return;

        tiempoRestante -= Time.deltaTime;
        if (tiempoRestante < 0) tiempoRestante = 0;

        if (uiManager != null)
            uiManager.ActualizarTiempo(tiempoRestante);

        if (tiempoRestante <= 0)
        {
            TerminarTurno();
        }
    }

    void IniciarTurno()
    {
        multiplicadorPuntos = 1;
        tiempoRestante = tiempoPorTurno;
        jugando = true;
        InputLocked = false;

        SpawnPersonajeDelTurno();
        ConfigurarSpawnerComida();

        if (powerUpSpawner != null)
            powerUpSpawner.ReiniciarSpawner();

        if (uiManager != null)
        {
            string nombreTurno = esTurnoGato ? "GATO" : "RATÓN";
            int puntosTurno = esTurnoGato ? GameData.Instance.puntajeGato : GameData.Instance.puntajeRaton;

            uiManager.ActualizarTurnoUI(nombreTurno, puntosTurno);
            uiManager.ActualizarTiempo(tiempoRestante);
        }
    }

    void SpawnPersonajeDelTurno()
    {
        if (personajeActual != null)
            Destroy(personajeActual);

        GameObject prefabAUsar = esTurnoGato ? prefabGato : prefabRaton;

        if (prefabAUsar == null || puntoSpawnPersonaje == null)
        {
            Debug.LogError("Falta asignar prefab o puntoSpawnPersonaje en GameplayManager.");
            return;
        }

        personajeActual = Instantiate(prefabAUsar, puntoSpawnPersonaje.position, Quaternion.identity);

        rayoActual = personajeActual.GetComponentInChildren<Ray>();

        if (rayoActual == null)
        {
            Debug.LogError("El personaje instanciado no tiene un Ray en sus hijos.");
        }
    }
    public void ActivarDoblePuntaje(float duracion)
    {
        if (rutinaDoblePuntos != null)
            StopCoroutine(rutinaDoblePuntos);

        rutinaDoblePuntos = StartCoroutine(DoblePuntajeCoroutine(duracion));
    }

    private System.Collections.IEnumerator DoblePuntajeCoroutine(float duracion)
    {
        multiplicadorPuntos = 2;
        Debug.Log("¡Doble puntaje activado!");

        yield return new WaitForSeconds(duracion);

        multiplicadorPuntos = 1;
        Debug.Log("Doble puntaje terminado");
    }

    void ConfigurarSpawnerComida()
    {
        if (foodSpawner == null) return;

        // 0 = comida gato, 1 = comida ratón
        foodSpawner.indexPrefab = esTurnoGato ? 0 : 1;
    }

    void TerminarTurno()
    {
        jugando = false;
        InputLocked = true;

        if (powerUpSpawner != null)
            powerUpSpawner.DetenerSpawner();

        LimpiarComida();
        LimpiarPowerUps();

        if (personajeActual != null)
            Destroy(personajeActual);

        if (esTurnoGato)
        {
            // Cambia al turno del ratón y recarga la misma escena
            GameData.Instance.turnoActual = 1;
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
        else
        {
            // Ya terminó el ratón, ahora pasa al siguiente mundo
            GameData.Instance.turnoActual = 0;
            GameData.Instance.mundoActual++;

            if (GameData.Instance.mundoActual >= 3)
            {
                SceneManager.LoadScene("Resultados");
            }
            else
            {
                SceneManager.LoadScene(nombreSiguienteEscena);
            }
        }
    }

    void LimpiarComida()
    {
        GameObject[] comidas = GameObject.FindGameObjectsWithTag("Food");
        foreach (GameObject food in comidas)
        {
            Destroy(food);
        }
    }

    void LimpiarPowerUps()
    {
        GameObject[] powerups = GameObject.FindGameObjectsWithTag("PowerUp");
        foreach (GameObject power in powerups)
        {
            Destroy(power);
        }
    }

    public void SumarPuntos(int puntos)
    {
        if (GameData.Instance == null) return;

        int puntosFinales = puntos * multiplicadorPuntos;
        GameData.Instance.SumarPuntos(esTurnoGato, puntosFinales);

        int puntosActuales = esTurnoGato ? GameData.Instance.puntajeGato : GameData.Instance.puntajeRaton;

        if (uiManager != null)
            uiManager.ActualizarPuntajeUI(puntosActuales);
    }
    public bool EsTurnoGato()
    {
        return esTurnoGato;
    }
}