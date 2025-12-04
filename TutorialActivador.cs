using UnityEngine;
using System.Collections;

public class ActivadorInstruccionesSimple : MonoBehaviour
{
    [Header("Configuración Básica")]
    public GameObject panelInstrucciones;
    public GameObject objetoDesactivador; // GameObject que contiene el collider desactivador

    [Header("Configuración de Animaciones")]
    public float duracionAnimacionEntrada = 0.5f;
    public float duracionAnimacionSalida = 0.3f;
    public float escalaInicial = 0.8f;
    public LeanTweenType easeEntrada = LeanTweenType.easeOutBack;
    public LeanTweenType easeSalida = LeanTweenType.easeInBack;

    [Header("Configuración de Sonido")]
    public AudioClip sonidoAparecer;
    public AudioClip sonidoDesaparecer;
    public AudioSource audioSource;
    public float volumenSonido = 0.7f;

    private CanvasGroup canvasGroup;
    private bool yaActivado = false;
    private bool instruccionesActivas = false;
    private Collider colliderDesactivador;

    private void Start()
    {
        // Asegurarse de que el panel esté oculto y preparado al inicio
        if (panelInstrucciones != null)
        {
            panelInstrucciones.SetActive(false);

            // Obtener o añadir CanvasGroup para animaciones de alpha
            canvasGroup = panelInstrucciones.GetComponent<CanvasGroup>();
            if (canvasGroup == null)
            {
                canvasGroup = panelInstrucciones.AddComponent<CanvasGroup>();
            }
        }

        // Obtener el collider desactivador del objeto asignado
        if (objetoDesactivador != null)
        {
            colliderDesactivador = objetoDesactivador.GetComponent<Collider>();
            if (colliderDesactivador != null)
            {
                colliderDesactivador.isTrigger = true;

                // Añadir script para detectar trigger en el desactivador
                if (objetoDesactivador.GetComponent<DesactivadorTrigger>() == null)
                {
                    objetoDesactivador.AddComponent<DesactivadorTrigger>().activador = this;
                }
            }
            else
            {
                Debug.LogError("No se encontró un Collider en el objeto desactivador: " + objetoDesactivador.name);
            }
        }

        // Configurar AudioSource si no está asignado
        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.volume = volumenSonido;
                audioSource.playOnAwake = false;
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        // Detectar si el jugador entra en el trigger de ACTIVACIÓN
        if (other.CompareTag("Player") && !yaActivado)
        {
            ActivarInstrucciones();
        }
    }

    public void ActivarInstrucciones()
    {
        // Si ya fue activado, no hacer nada
        if (yaActivado) return;

        // Marcar como activado
        yaActivado = true;
        instruccionesActivas = true;

        // Mostrar el panel con animación
        MostrarConAnimacion();

        // Opcional: Desactivar este collider para que no se active más
        Collider propioCollider = GetComponent<Collider>();
        if (propioCollider != null)
        {
            propioCollider.enabled = false;
        }
    }

    public void DesactivarInstrucciones()
    {
        if (!instruccionesActivas) return;

        instruccionesActivas = false;
        StartCoroutine(OcultarConAnimacion());

        // Opcional: Desactivar el collider desactivador
        if (colliderDesactivador != null)
        {
            colliderDesactivador.enabled = false;
        }
    }

    // Método público para que el desactivador pueda llamarlo
    public void NotificarDesactivador()
    {
        DesactivarInstrucciones();
    }

    private void MostrarConAnimacion()
    {
        // Activar el panel
        panelInstrucciones.SetActive(true);

        // Configurar estado inicial para la animación
        if (canvasGroup != null)
        {
            canvasGroup.alpha = 0f;
        }

        panelInstrucciones.transform.localScale = Vector3.one * escalaInicial;

        // Animación de entrada
        if (canvasGroup != null)
        {
            LeanTween.alphaCanvas(canvasGroup, 1f, duracionAnimacionEntrada)
                     .setEase(easeEntrada);
        }

        LeanTween.scale(panelInstrucciones, Vector3.one, duracionAnimacionEntrada)
                 .setEase(easeEntrada);

        // Reproducir sonido
        if (sonidoAparecer != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoAparecer);
        }
    }

    private IEnumerator OcultarConAnimacion()
    {
        // Animación de salida
        if (canvasGroup != null)
        {
            LeanTween.alphaCanvas(canvasGroup, 0f, duracionAnimacionSalida)
                     .setEase(easeSalida);
        }

        LeanTween.scale(panelInstrucciones, Vector3.one * escalaInicial, duracionAnimacionSalida)
                 .setEase(easeSalida);

        // Reproducir sonido de desaparición
        if (sonidoDesaparecer != null && audioSource != null)
        {
            audioSource.PlayOneShot(sonidoDesaparecer);
        }

        // Esperar a que termine la animación antes de desactivar
        yield return new WaitForSeconds(duracionAnimacionSalida);

        // Desactivar el panel
        panelInstrucciones.SetActive(false);
    }

    // Método para probar manualmente desde el inspector
    [ContextMenu("Probar Activación")]
    public void ProbarActivacion()
    {
        ActivarInstrucciones();
    }

    [ContextMenu("Probar Desactivación")]
    public void ProbarDesactivacion()
    {
        DesactivarInstrucciones();
    }

    // Método para reiniciar el activador (opcional)
    [ContextMenu("Reiniciar Activador")]
    public void ReiniciarActivador()
    {
        yaActivado = false;
        instruccionesActivas = false;

        // Reactivar colliders si es necesario
        Collider propioCollider = GetComponent<Collider>();
        if (propioCollider != null)
        {
            propioCollider.enabled = true;
        }

        if (colliderDesactivador != null)
        {
            colliderDesactivador.enabled = true;
        }
    }

    private void OnDisable()
    {
        // Limpiar animaciones si el objeto se desactiva
        if (panelInstrucciones != null)
        {
            LeanTween.cancel(panelInstrucciones);
        }
    }
}

// Script auxiliar para el desactivador
public class DesactivadorTrigger : MonoBehaviour
{
    public ActivadorInstruccionesSimple activador;

    private void OnTriggerEnter(Collider other)
    {
        // Detectar si el jugador entra en el trigger de DESACTIVACIÓN
        if (other.CompareTag("Player") && activador != null)
        {
            activador.NotificarDesactivador();
        }
    }
}