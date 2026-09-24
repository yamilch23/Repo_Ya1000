using UnityEngine;

public class Food : MonoBehaviour
{
    public float speed = 5f;
    public int score = 10;

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.InputLocked) return;
        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Ray"))
        {
            GameManager.Instance?.SumarPuntos(score);
            Destroy(gameObject);
        }
        else if (other.CompareTag("Limit"))
        {
            Destroy(gameObject);
        }
    }
}