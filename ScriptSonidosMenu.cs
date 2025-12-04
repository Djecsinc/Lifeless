using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class AudioAnimacionManager : MonoBehaviour
{
    [Header("Referencia AudioSource")]
    public AudioSource audioSource; // Asigna este AudioSource manualmente

    [Header("Configuración de Sonidos")]
    public AudioClip sonidoClick;
    public AudioClip sonidoHover;
    public AudioClip sonidoAbrirPanel;
    public AudioClip sonidoCerrarPanel;

    [Header("Configuración Animación Botones")]
    public float escalaHover = 1.05f;
    public float escalaClick = 0.95f;
    public float duracionAnimacionBoton = 0.2f;
    public LeanTweenType easeBoton = LeanTweenType.easeOutQuad;

    // No necesitamos Start() porque el AudioSource se asigna manualmente

    // MÉTODOS DE SONIDO
    public void ReproducirSonido(AudioClip clip)
    {
        if (clip != null && audioSource != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void ReproducirSonidoClick()
    {
        ReproducirSonido(sonidoClick);
    }

    public void ReproducirSonidoHover()
    {
        ReproducirSonido(sonidoHover);
    }

    public void ReproducirSonidoAbrirPanel()
    {
        ReproducirSonido(sonidoAbrirPanel);
    }

    public void ReproducirSonidoCerrarPanel()
    {
        ReproducirSonido(sonidoCerrarPanel);
    }

    // MÉTODOS DE ANIMACIÓN DE BOTONES
    public void AnimarHoverBoton(GameObject boton)
    {
        if (boton != null)
        {
            LeanTween.cancel(boton);
            LeanTween.scale(boton, Vector3.one * escalaHover, duracionAnimacionBoton)
                     .setEase(easeBoton);
        }
    }

    public void AnimarSalidaHoverBoton(GameObject boton)
    {
        if (boton != null)
        {
            LeanTween.cancel(boton);
            LeanTween.scale(boton, Vector3.one, duracionAnimacionBoton)
                     .setEase(easeBoton);
        }
    }

    public void AnimarClickBoton(GameObject boton)
    {
        if (boton != null)
        {
            LeanTween.cancel(boton);
            LeanTween.sequence()
                .append(LeanTween.scale(boton, Vector3.one * escalaClick, duracionAnimacionBoton * 0.5f).setEase(easeBoton))
                .append(LeanTween.scale(boton, Vector3.one, duracionAnimacionBoton * 0.5f).setEase(easeBoton));
        }
    }
}
