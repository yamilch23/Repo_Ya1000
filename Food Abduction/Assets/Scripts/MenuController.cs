using UnityEngine;
using UnityEngine.SceneManagement; // Esto es obligatorio para cambiar de escena

public class MenuController : MonoBehaviour
{
    [Header("Configuración de Escena")]
    // ¡Asegúrate de escribir el nombre EXACTO de tu escena de juego!
    public string nombreEscenaJuego = "Gameplay"; 

    // Esta función la usará el Botón JUGAR
    public void BotonJugar()
    {
        Debug.Log("Cargando la escena: " + nombreEscenaJuego);
        SceneManager.LoadScene(nombreEscenaJuego);
    }

    // Esta función la usará el Botón SALIR
    public void BotonSalir()
    {
        Debug.Log("Saliendo del juego...");
        Application.Quit(); // Cierra el juego (solo funciona en la build final)

        // Esto es solo para que se detenga el Editor de Unity cuando pruebas
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
        #endif
    }
}