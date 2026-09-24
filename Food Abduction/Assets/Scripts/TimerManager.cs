using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public static TimerManager Instance;

    public float turnTime = 30f;

    private float currentTime;
    private bool running;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }
    }

    void Update()
    {
        if (!running) return;

        currentTime -= Time.deltaTime;
        if (currentTime < 0f) currentTime = 0f;

        if (UIManager.Instance) UIManager.Instance.ActualizarTiempo(currentTime);

        if (currentTime <= 0f)
        {
            running = false;
            GameManager.Instance.SiguienteTurno();
        }
    }

    public void StartTimer()
    {
        currentTime = turnTime;
        running = true;
        if (UIManager.Instance) UIManager.Instance.ActualizarTiempo(currentTime);
    }

    public void StopTimer() => running = false;
}