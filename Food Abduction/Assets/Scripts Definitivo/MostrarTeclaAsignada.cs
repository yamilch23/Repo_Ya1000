using UnityEngine;
using TMPro;

public class MostrarTeclaAsignada : MonoBehaviour
{
    // Elegimos qué queremos mostrar desde el propio Inspector de Unity
    private enum TipoControl { Comida, Rayo }
    [SerializeField] private TipoControl queMostrar;

    [Header("Referencias")]
    [SerializeField] private FoodSpawner foodSpawner;
    [SerializeField] private Ray ray; // Reemplaza por el nombre exacto de tu script del rayo

    private TextMeshProUGUI componenteTexto;

    private void Awake()
    {
        componenteTexto = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (queMostrar == TipoControl.Comida && foodSpawner != null)
        {
            componenteTexto.text = foodSpawner.teclaCarga.ToString();
        }
        else if (queMostrar == TipoControl.Rayo && ray != null)
        {
            componenteTexto.text = ray.tecla.ToString();
        }
    }
}
