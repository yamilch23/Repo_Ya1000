using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    [Header("Prefab único de Power-Up")]
    public GameObject powerUpPrefab;

    [Header("Sprites por tipo")]
    public Sprite spriteRayoAmpliado;
    public Sprite spriteDoblePuntos;

    [Header("Spawner")]
    public float spawnInterval = 5f;
    public float spawnDelay = 2f;

    [Header("Velocidad")]
    public float minSpeed = 2f;
    public float maxSpeed = 4f;

    public void ReiniciarSpawner()
    {
        CancelInvoke(nameof(Spawn));
        InvokeRepeating(nameof(Spawn), spawnDelay, spawnInterval);
    }

    public void DetenerSpawner() => CancelInvoke(nameof(Spawn));

    void Spawn()
    {
        if (!powerUpPrefab) return;

        var go = Instantiate(powerUpPrefab, transform.position, Quaternion.identity);
        var pu = go.GetComponent<PowerUp>();
        if (!pu) return;

        // 50% Rayo Ampliado, 50% Doble Puntos
        pu.type = Random.value < 0.5f ? PowerUpType.RayoAmpliado : PowerUpType.DoblePuntos;

        // Cambiamos el sprite según el tipo
        var sr = go.GetComponent<SpriteRenderer>();
        if (sr)
        {
            sr.sprite = pu.type == PowerUpType.RayoAmpliado
                ? spriteRayoAmpliado
                : spriteDoblePuntos;
        }

        pu.speed = Random.Range(minSpeed, maxSpeed);
    }
}