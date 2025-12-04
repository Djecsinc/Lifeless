using UnityEngine.EventSystems;
using UnityEngine;
using UnityEngine.UI;

public class ScriptUIBotonesSonido : MonoBehaviour, IPointerEnterHandler, IPointerClickHandler, IPointerExitHandler
{
    [Header("Configuración de Sonidos")]
    public AudioClip sonidoHover;
    public AudioClip sonidoClick;
    public AudioSource fuenteAudio;

    [Header("Configuración de Animaciones LeanTween")]
    public float escalaHover = 1.05f;
    public float escalaClick = 0.95f;
    public float duracionHover = 0.2f;
    public float duracionClick = 0.1f;

    private Vector3 escalaOriginal;

    private void Awake()
    {
        // Guardar la escala original en Awake para asegurar que se ejecute primero
        escalaOriginal = transform.localScale;
    }

    private void Start()
    {
        // Forzar la escala original al inicio
        transform.localScale = escalaOriginal;
    }

    private void OnEnable()
    {
        // Restablecer escala original cada vez que se active el objeto
        transform.localScale = escalaOriginal;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        // Solo animar si el botón es interactuable
        Button boton = GetComponent<Button>();
        if (boton != null && !boton.interactable) return;

        // Sonido
        if (fuenteAudio != null && sonidoHover != null)
            fuenteAudio.PlayOneShot(sonidoHover);

        // Animación
        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, escalaOriginal * escalaHover, duracionHover)
                 .setEase(LeanTweenType.easeOutBack);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Button boton = GetComponent<Button>();
        if (boton != null && !boton.interactable) return;

        LeanTween.cancel(gameObject);
        LeanTween.scale(gameObject, escalaOriginal, duracionHover)
                 .setEase(LeanTweenType.easeOutBack);
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Button boton = GetComponent<Button>();
        if (boton != null && !boton.interactable) return;

        if (fuenteAudio != null && sonidoClick != null)
            fuenteAudio.PlayOneShot(sonidoClick);

        LeanTween.cancel(gameObject);
        LeanTween.sequence()
            .append(LeanTween.scale(gameObject, escalaOriginal * escalaClick, duracionClick))
            .append(LeanTween.scale(gameObject, escalaOriginal, duracionClick));
    }
}