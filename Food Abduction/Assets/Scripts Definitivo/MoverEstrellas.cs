using UnityEngine;

public class MoverEstrellas : MonoBehaviour
{
    public float velocidad = 1f; // Qué tan rápido se mueven
    public float limiteY = 10f;  // Hasta dónde suben antes de reiniciar

    void Update()
    {
        // Mueve la estrella hacia arriba
        transform.Translate(Vector3.up * velocidad * Time.deltaTime);

        // Si la estrella sube demasiado, la devuelve abajo
        if (transform.position.y > limiteY)
        {
            transform.position = new Vector3(transform.position.x, -limiteY, transform.position.z);
        }
    }
}