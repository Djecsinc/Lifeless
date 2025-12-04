using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneChanger : MonoBehaviour
{
    [Header("Configuración de Cambio de Escena")]
    public string nombreEscena;
    public float delayCambioEscena = 0.5f;
    public bool usarAnimacion = true;

    [Header("Referencias")]
    private Button boton;

    private void Start()
    {
        

        // Asignar el evento de click
        if (boton != null)
        {
            boton.onClick.AddListener(CambiarEscena);
        }
    }

    public void CambiarEscena()
    {
        // Verificar que el nombre de la escena no esté vacío
        if (string.IsNullOrEmpty(nombreEscena))
        {
            Debug.LogError("Nombre de escena no asignado en: " + gameObject.name);
            return;
        }


        // Desactivar el botón para evitar múltiples clicks
        if (boton != null)
        {
            boton.interactable = false;
        }

        if (usarAnimacion)
        {
            // Cambiar escena después del delay
            Invoke(nameof(CambiarEscenaReal), delayCambioEscena);
        }
        else
        {
            // Cambiar escena inmediatamente
            TransitionManager.Instance.LoadScene(TransitionManager.SCENE_NAME_GAME);
        }
    }

    private void CambiarEscenaReal()
    {
        Debug.Log("Cambiando a escena: " + nombreEscena);
        SceneManager.LoadScene(nombreEscena);
    }

    private void OnDestroy()
    {
        // Limpiar el evento
        if (boton != null)
        {
            boton.onClick.RemoveListener(CambiarEscena);
        }
    }
}