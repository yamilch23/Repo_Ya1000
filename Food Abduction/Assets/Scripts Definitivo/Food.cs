using UnityEngine;

public class Food : MonoBehaviour
{
    [Header("Movimiento")]
    public float speed = 5f;

    [Header("Puntos")]
    public int puntosAlAtrapar = 10;

    void Update()
    {
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ray"))
        {
            if (GameplayManager.Instance != null)
            {
                GameplayManager.Instance.SumarPuntos(puntosAlAtrapar);
            }

            Destroy(gameObject);
        }
        else if (other.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }
    }
}