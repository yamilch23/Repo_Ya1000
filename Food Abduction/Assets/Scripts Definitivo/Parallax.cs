using UnityEngine;

public class Parallax : MonoBehaviour
{
    [Header("Configuración de Movimiento")]
    public float velocidad  ;

    [Header("Límites de Reinicio (X)")]
    public float limiteIzquierda; // Donde desaparece por la izquierda
    public float limiteDerecha;    // Donde reaparece por la derecha

    void Update()
    {
        // Mueve el objeto hacia la IZQUIERDA
        transform.Translate(Vector3.left * velocidad * Time.deltaTime);

        // Si el objeto supera el límite izquierdo (es decir, es más pequeño que -15)
        if (transform.position.x < limiteIzquierda)
        {
            // Lo teletransporta a la derecha
            transform.position = new Vector3(limiteDerecha, transform.position.y, transform.position.z);
        }
    }
}