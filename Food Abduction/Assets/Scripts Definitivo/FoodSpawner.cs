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
    public float velocidadAumento = 0.5f; // Qué tan rápido sube el slider

    [Header("Tiempos y Anti-Trampas")]
    public float cooldownTime = 1f;
    public float tiempoMaximoCarga = 5f;

    [Header("Tecla de Prueba (Luego lo hacemos dinámico)")]
    public KeyCode teclaCarga = KeyCode.A;

    private bool charging;
    private float power;
    private float nextShootTime;
    private float tiempoCargando;

    void OnEnable()
    {
        // Al activarse (nuevo turno), reseteamos todo
        charging = false;
        power = 0f;
        tiempoCargando = 0f;
        nextShootTime = Time.time; // Permite disparar de inmediato al empezar

        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }

    void Update()
    {
        if (GameplayManager.Instance != null && GameplayManager.Instance.InputLocked) return;
        if (Time.time < nextShootTime) return;

        // 1. Empezar a cargar
        if (!charging && Input.GetKeyDown(teclaCarga))
        {
            charging = true;
            power = 0f;
            tiempoCargando = 0f;
        }

        // 2. Mientras carga
        if (charging)
        {
            power = Mathf.Clamp01(power + (Time.deltaTime * velocidadAumento));
            tiempoCargando += Time.deltaTime;

            if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(power);

            // Anti-Trampas: Si llega al tiempo máximo o al 100% de fuerza, se auto-lanza
            if (tiempoCargando >= tiempoMaximoCarga || power >= 1f)
            {
                if (tiempoCargando >= tiempoMaximoCarga) power = Random.Range(0.3f, 1f); // Fuerza random si es trampa
                Shoot();
                charging = false;
                return;
            }

            // 3. Al soltar la tecla
            if (Input.GetKeyUp(teclaCarga))
            {
                Shoot();
                charging = false;
            }
        }
    }

    void Shoot()
    {
        if (foodPrefabs == null || foodPrefabs.Length == 0 || !foodPrefabs[indexPrefab]) return;

        float speed = Mathf.Lerp(minSpeed, maxSpeed, power);
        GameObject go = Instantiate(foodPrefabs[indexPrefab], transform.position, Quaternion.identity);

        Food f = go.GetComponent<Food>();
        if (f != null) f.speed = speed;

        power = 0f;
        tiempoCargando = 0f;
        nextShootTime = Time.time + cooldownTime;

        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }

    public void DetenerSpawner()
    {
        // En este sistema manual no hay InvokeRepeating que detener, 
        // pero lo dejamos por si el GameplayManager lo llama.
        charging = false;
        if (UIManager.Instance) UIManager.Instance.ActualizarCooldownComida(0f);
    }
}