using UnityEngine;

public enum PowerUpType { RayoAmpliado, DoblePuntos }

public class PowerUp : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 4f;

    [Header("Efecto")]
    public PowerUpType tipo;
    public float duracionEfecto = 5f;
    public float multiplicadorAncho = 2f; // Solo para RayoAmpliado

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ray"))
        {
            // Buscamos el script Ray en el objeto que nos tocó
            Ray rayo = other.GetComponent<Ray>();
            if (rayo != null)
            {
                switch (tipo)
                {
                    case PowerUpType.RayoAmpliado:
                        rayo.ActivarPowerUpAncho(multiplicadorAncho, duracionEfecto);
                        break;
                    case PowerUpType.DoblePuntos:
                        if (GameplayManager.Instance != null)
                        {
                            GameplayManager.Instance.ActivarDoblePuntaje(duracionEfecto);
                        }
                        break;
                }
            }
            Destroy(gameObject);
        }
        else if (other.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }
    }
}