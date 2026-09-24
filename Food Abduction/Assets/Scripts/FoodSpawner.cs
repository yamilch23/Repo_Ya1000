using UnityEngine;

public class FoodSpawner : MonoBehaviour
{
    [Header("Comida")]
    public GameObject foodPrefab;

    [Header("Velocidad")]
    public float minSpeed = 2f;
    public float maxSpeed = 6f;

    [Header("Carga")]
    public float chargeTime = 2f;
    public float cooldownTime = 1f;

    private bool charging;
    private float power;
    private float nextShootTime;

    void Start()
    {
        if (UIManager.Instance) UIManager.Instance.SetBarraLanzamiento(0f);
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.InputLocked) return;

        if (!charging && Time.time >= nextShootTime && SimpleInput.ChargePressed())
            charging = true;

        if (charging)
        {
            power = Mathf.Clamp01(power + Time.deltaTime / chargeTime);
            if (UIManager.Instance) UIManager.Instance.SetBarraLanzamiento(power);

            if (SimpleInput.ChargeReleased())
            {
                Shoot();
                charging = false;
                power = 0f;
                nextShootTime = Time.time + cooldownTime;
                if (UIManager.Instance) UIManager.Instance.SetBarraLanzamiento(0f);
            }
        }
    }

    void Shoot()
    {
        if (!foodPrefab) return;

        float speed = Mathf.Lerp(minSpeed, maxSpeed, power);
        var go = Instantiate(foodPrefab, transform.position, Quaternion.identity);
        var f = go.GetComponent<Food>();
        if (f) f.speed = speed;
    }
}