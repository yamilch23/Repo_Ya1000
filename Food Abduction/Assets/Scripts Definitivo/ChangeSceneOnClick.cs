using UnityEngine;
using UnityEngine.SceneManagement; // Necesario para cambiar de escena

public class ChangeSceneOnClick : MonoBehaviour
{
    // Nombre exacto de tu escena de juego
    [SerializeField] private string sceneToLoad = "Gameplay";

    private void Update()
    {
        // Detecta el clic izquierdo del mouse o un toque en la pantalla de un móvil
        if (Input.GetMouseButtonDown(0))
        {
            LoadNextScene();
        }
    }

    public void LoadNextScene()
    {
        // Carga la escena indicada
        SceneManager.LoadScene(sceneToLoad);
    }
}
