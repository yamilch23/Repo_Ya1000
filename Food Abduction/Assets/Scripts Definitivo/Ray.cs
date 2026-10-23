using System.Collections;
using UnityEngine;

public class Ray : MonoBehaviour
{

    [Header("Configuración")]
    public float duracionRayo = 0.2f;
    public float tiempoRecarga = 2f;

    [Header("Tecla")]
    public KeyCode tecla = KeyCode.S;

    [Header("Power-Up")]
    [Range(1f, 5f)]
    public float multiplicadorAncho = 1f;

    private BoxCollider2D colisionador;
    private SpriteRenderer sprite;
    private bool enRecarga;

    private Vector3 escalaOriginal;
    private Vector2 tamañoColliderOriginal;

    void Start()
    {
        colisionador = GetComponent<BoxCollider2D>();
        sprite = GetComponent<SpriteRenderer>();

        escalaOriginal = transform.localScale;
        if (colisionador) tamañoColliderOriginal = colisionador.size;

        if (sprite) sprite.enabled = false;
        if (colisionador) colisionador.enabled = false;

        AplicarAncho();

        if (UIManager.Instance != null) UIManager.Instance.ActualizarCooldownRayo(1f);
    }

    void Update()
    {
        if (GameplayManager.Instance != null && GameplayManager.Instance.InputLocked) return;
        if (enRecarga) return;

        if (Input.GetKeyDown(tecla))
        {
            StartCoroutine(DispararRayo());
        }
    }

    IEnumerator DispararRayo()
    {
        enRecarga = true;

        if (UIManager.Instance != null) UIManager.Instance.ActualizarCooldownRayo(0f);

        if (sprite) sprite.enabled = true;
        if (colisionador) colisionador.enabled = true;

        yield return new WaitForSeconds(duracionRayo);

        if (sprite) sprite.enabled = false;
        if (colisionador) colisionador.enabled = false;

        float t = 0f;
        while (t < tiempoRecarga)
        {
            t += Time.deltaTime;
            float valor = t / tiempoRecarga;
            if (UIManager.Instance != null) UIManager.Instance.ActualizarCooldownRayo(valor);
            yield return null;
        }

        if (UIManager.Instance != null) UIManager.Instance.ActualizarCooldownRayo(1f);
        enRecarga = false;
    }

    public void AplicarAncho()
    {
        transform.localScale = new Vector3(
            escalaOriginal.x * multiplicadorAncho,
            escalaOriginal.y,
            escalaOriginal.z
        );

        if (colisionador)
        {
            colisionador.size = new Vector2(
                tamañoColliderOriginal.x * multiplicadorAncho,
                tamañoColliderOriginal.y
            );
        }
    }

    public void ActivarPowerUpAncho(float multiplicador, float duracion)
    {
        StartCoroutine(PowerUpAnchoCoroutine(multiplicador, duracion));
    }

    IEnumerator PowerUpAnchoCoroutine(float multiplicador, float duracion)
    {
        multiplicadorAncho = multiplicador;
        AplicarAncho();

        yield return new WaitForSeconds(duracion);

        multiplicadorAncho = 1f;
        AplicarAncho();
    }
}