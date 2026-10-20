using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Prefabs de Power-Up")]
    public GameObject[] powerUpPrefabs; // Arrastra PowerX2 y PowerArea

    [Header("Intervalos (aleatorios)")]
    public float intervaloMin = 8f;    // Mínimo tiempo entre spawns
    public float intervaloMax = 15f;   // Máximo tiempo entre spawns
    public float delayInicial = 5f;    // Espera antes del primer power-up

    void Start()
    {
        // Programa el primer spawn
        Invoke(nameof(Spawn), delayInicial);
    }

    void Spawn()
    {
        if (powerUpPrefabs == null || powerUpPrefabs.Length == 0)
        {
            Debug.LogError("¡El array de powerUpPrefabs está vacío!");
            return;
        }

        // Elegimos un prefab aleatorio
        int index = Random.Range(0, powerUpPrefabs.Length);
        GameObject prefab = powerUpPrefabs[index];

        if (prefab)
        {
            Instantiate(prefab, transform.position, Quaternion.identity);
            Debug.Log($"Power-Up spawneado: {prefab.name}");
        }

        // Programamos el siguiente spawn con tiempo aleatorio
        float siguiente = Random.Range(intervaloMin, intervaloMax);
        Invoke(nameof(Spawn), siguiente);
    }

    // Método público para detener el spawner cuando acabe el turno
    public void DetenerSpawner()
    {
        CancelInvoke(nameof(Spawn));
    }

    // Método para reiniciar el spawner al empezar un turno
    public void ReiniciarSpawner()
    {
        CancelInvoke(nameof(Spawn));
        Invoke(nameof(Spawn), delayInicial);
    }
}