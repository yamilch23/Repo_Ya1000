using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [Header("Prefabs de Comida")]
    public GameObject[] foodPrefabs;

    [Header("Index a lanzar")]
    public int indexPrefab = 0;
   

    [Header("Configuración de Fuerza")]
    public float minSpeed = 2f;
    public float maxSpeed = 8f;
    public float velocidadAumento = 0.5f;

    [Header("Tiempos y Anti-Trampas")]
    public float cooldownTime = 1f;
    public float tiempoMaximoCarga = 5f;    // Si mantiene presionado
    public float tiempoMaximoInactivo = 5f; // Si no presiona NADA

    [Header("Tecla")]
    public KeyCode teclaCarga = KeyCode.A;

    private bool charging;
    private float power;
    private float nextShootTime;
    private float tiempoCargando;
    private float tiempoInactivo;

    void OnEnable()
    {
        ResetearEstado();
        nextShootTime = Time.time; // Permite disparar de inmediato al empezar
        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }

    void Update()
    {
        if (GameplayManager.Instance != null && GameplayManager.Instance.InputLocked) return;

        // 1. Si está en Cooldown, no hace nada y resetea inactividad
        if (Time.time < nextShootTime)
        {
            tiempoInactivo = 0f;
            return;
        }

        // 2. Lógica de Inactividad (No está presionando nada)
        if (!charging)
        {
            tiempoInactivo += Time.deltaTime;
            if (tiempoInactivo >= tiempoMaximoInactivo)
            {
                // Disparo automático por inactividad (Fuerza aleatoria)
                ExecuteShoot(Random.Range(0.3f, 1f));
                return;
            }
        }

        // 3. Lógica de Carga Manual
        ManejarInputCarga();
    }

    void ManejarInputCarga()
    {
        // Empezar a cargar
        if (!charging && Input.GetKeyDown(teclaCarga))
        {
            charging = true;
            power = 0f;
            tiempoCargando = 0f;
            tiempoInactivo = 0f; // Cancelamos el contador de inactividad
        }

        // Mientras se mantiene presionado
        if (charging)
        {
            power = Mathf.Clamp01(power + (Time.deltaTime * velocidadAumento));
            tiempoCargando += Time.deltaTime;

            // Actualizamos el slider SOLO cuando carga
            if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(power);

            // Anti-Trampas: Se pasa del tiempo de carga o llega al 100%
            if (tiempoCargando >= tiempoMaximoCarga || power >= 1f)
            {
                float fuerzaFinal = (tiempoCargando >= tiempoMaximoCarga) ? Random.Range(0.3f, 1f) : power;
                ExecuteShoot(fuerzaFinal);
                return;
            }

            // El jugador suelta la tecla
            if (Input.GetKeyUp(teclaCarga))
            {
                ExecuteShoot(power);
            }
        }
    }

    // Función unificada que hace el disparo y resetea TODO
    void ExecuteShoot(float fuerza)
    {
        // Disparamos la comida
        if (foodPrefabs != null && foodPrefabs.Length > 0 && foodPrefabs[indexPrefab] != null)
        {
            float speed = Mathf.Lerp(minSpeed, maxSpeed, fuerza);
            GameObject go = Instantiate(foodPrefabs[indexPrefab], transform.position, Quaternion.identity);

            Food f = go.GetComponent<Food>();
            if (f != null) f.speed = speed;
        }

        // Reseteamos los estados
        ResetearEstado();

        // Aplicamos cooldown
        nextShootTime = Time.time + cooldownTime;

        // Reseteamos el slider visualmente a 0
        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }

    void ResetearEstado()
    {
        charging = false;
        power = 0f;
        tiempoCargando = 0f;
        tiempoInactivo = 0f;
    }

    public void DetenerSpawner()
    {
        ResetearEstado();
        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }
}