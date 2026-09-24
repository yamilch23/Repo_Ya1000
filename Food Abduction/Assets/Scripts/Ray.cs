using System.Collections;
using UnityEngine;

public class Ray : MonoBehaviour
{
    [Header("Configuración")]
    public float rayDuration = 0.2f;
    public float cooldownTime = 2f;

    [Header("Referencias")]
    public GameObject rayoVisual;
    public BoxCollider2D rayCollider;

    [Header("Escala base (la del inspector)")]
    public Vector3 rayoScale = new Vector3(1.49f, 6.28f, 6.28f);
    public Vector2 rayColliderSize = new Vector2(1f, 0.72f);

    [Header("Power-Up Rayo")]
    public float widthMultiplier = 2f;

    private bool onCooldown;
    private WaitForSeconds rayDelay;

    void Start()
    {
        rayDelay = new WaitForSeconds(rayDuration);

        if (rayoVisual) { rayoVisual.transform.localScale = rayoScale; rayoVisual.SetActive(false); }
        if (rayCollider) { rayCollider.size = rayColliderSize; rayCollider.enabled = false; }
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.InputLocked) return;

        if (!onCooldown && SimpleInput.ShootPressed())
            StartCoroutine(ActivateRay());
    }

    IEnumerator ActivateRay()
    {
        onCooldown = true;

        if (rayCollider) rayCollider.enabled = true;
        if (rayoVisual) rayoVisual.SetActive(true);

        if (UIManager.Instance) UIManager.Instance.SetBarraRecarga(0f);

        yield return rayDelay;

        if (rayCollider) rayCollider.enabled = false;
        if (rayoVisual) rayoVisual.SetActive(false);

        float e = 0f;
        while (e < cooldownTime)
        {
            e += Time.deltaTime;
            if (UIManager.Instance) UIManager.Instance.SetBarraRecarga(e / cooldownTime);
            yield return null;
        }

        if (UIManager.Instance) UIManager.Instance.SetBarraRecarga(1f);
        onCooldown = false;
    }

    public void SetExpanded(bool expanded)
    {
        float mult = expanded ? widthMultiplier : 1f;

        if (rayoVisual)
            rayoVisual.transform.localScale = new Vector3(rayoScale.x * mult, rayoScale.y, rayoScale.z);

        if (rayCollider)
            rayCollider.size = new Vector2(rayColliderSize.x * mult, rayColliderSize.y);
    }
}