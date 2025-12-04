using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class FadeInYCambioEscena : MonoBehaviour
{
    [Header("Configuración del Fade")]
    public GameObject panelFade;
    public float duracionFade = 2f;
    public LeanTweenType easeType = LeanTweenType.linear;

    [Header("Configuración de Escena")]
    public string nombreSiguienteEscena;
    public int indiceSiguienteEscena = -1;

    [Header("Configuración Opcional")]
    public bool desactivarDespuesDeUsar = true;
    public AudioClip sonidoFade;
    public AudioSource audioSource;

    private CanvasGroup canvasGroup;
    private bool yaActivado = false;

    private void Start()
    {
        // Configurar el panel de fade
        if (panelFade != null)
        {
            // Obtener o añadir CanvasGroup
            canvasGroup = panelFade.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panelFade.AddComponent<CanvasGroup>();
            }

            // Inicializar transparente
            canvasGroup.alpha = 0f;
            panelFade.SetActive(false);
        }

        // Configurar AudioSource si es necesario
        if (audioSource == null && sonidoFade != null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !yaActivado)
        {
            IniciarTransicion();
        }
    }

    public void IniciarTransicion()
    {
        if (yaActivado) return;

        yaActivado = true;
        StartCoroutine(ProcesoTransicion());

        // Desactivar collider si se configura así
        if (desactivarDespuesDeUsar)
        {
            Collider collider = GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = false;
            }
        }
    }

    private IEnumerator ProcesoTransicion()
    {
        // Activar el panel
        if (panelFade != null)
        {
            panelFade.SetActive(true);
        }

        // Reproducir sonido si hay
        if (sonidoFade != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoFade);
        }

        // Hacer fade in
        yield return StartCoroutine(HacerFadeIn());

        // Cambiar de escena después de completar el fade
        CambiarEscena();
    }

    private IEnumerator HacerFadeIn()
    {
        if (canvasGroup != null)
        {
            // Animación de fade in
            LeanTween.alphaCanvas(canvasGroup, 1f, duracionFade)
                     .setEase(easeType);

            // Esperar a que termine la animación
            yield return new WaitForSeconds(duracionFade);
        }
        else
        {
            // Si no hay canvasGroup, esperar el tiempo de todas formas
            yield return new WaitForSeconds(duracionFade);
        }
    }

    private void CambiarEscena()
    {
        // Determinar qué escena cargar
        if (!string.IsNullOrEmpty(nombreSiguienteEscena))
        {
            SceneManager.LoadScene(nombreSiguienteEscena);
        }
        else if (indiceSiguienteEscena >= 0)
        {
            SceneManager.LoadScene(indiceSiguienteEscena);
        }
        else
        {
            Debug.LogWarning("No se ha configurado una escena destino. Cargando la siguiente escena en build order.");
            int siguienteEscena = SceneManager.GetActiveScene().buildIndex + 1;
            if (siguienteEscena < SceneManager.sceneCountInBuildSettings)
            {
                SceneManager.LoadScene(siguienteEscena);
            }
            else
            {
                Debug.LogError("No hay más escenas en el build order.");
            }
        }
    }

    // Método para activar manualmente desde otros scripts
    public void ActivarTransicionManual()
    {
        IniciarTransicion();
    }

    // Método para probar desde el inspector
    [ContextMenu("Probar Transición")]
    public void ProbarTransicion()
    {
        IniciarTransicion();
    }

    // Método para configurar escena por nombre
    public void ConfigurarSiguienteEscena(string nombreEscena)
    {
        nombreSiguienteEscena = nombreEscena;
        indiceSiguienteEscena = -1;
    }

    // Método para configurar escena por índice
    public void ConfigurarSiguienteEscena(int indiceEscena)
    {
        indiceSiguienteEscena = indiceEscena;
        nombreSiguienteEscena = "";
    }

    private void OnValidate()
    {
        // Validación en el editor
        if (panelFade != null && panelFade.GetComponent<CanvasGroup>() == null)
        {
            Debug.LogWarning("El panel de fade necesita un CanvasGroup para funcionar correctamente.");
        }
    }
}