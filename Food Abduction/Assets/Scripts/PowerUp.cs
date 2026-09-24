using UnityEngine;

public enum PowerUpType { RayoAmpliado, DoblePuntos }

public class PowerUp : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 4f;

    [HideInInspector] public PowerUpType type;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.InputLocked) return;
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ray"))
        {
            GameManager.Instance?.ActivarPowerUp(type);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }
    }
}