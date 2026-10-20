using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;

public class SalirAlMenu : MonoBehaviour
{
    [Header("Configuración")]
    public PlayableDirector director;
    public string nombreEscenaMenu; // ¡Debe coincidir EXACTO con el nombre de tu escena!

    void Start()
    {
        // Nos suscribimos al evento que avisa cuando el Timeline termina
        director.stopped += AlTerminarCinematica;
    }

    // Esta función se ejecuta automáticamente cuando el Timeline se detiene
    void AlTerminarCinematica(PlayableDirector obj)
    {
        // Carga la escena del menú
        SceneManager.LoadScene(nombreEscenaMenu);
    }

    // Limpiamos el evento para evitar errores
    void OnDestroy()
    {
        if (director != null)
        {
            director.stopped -= AlTerminarCinematica;
        }
    }
}