using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System;

public class VideoPlayerController : MonoBehaviour
{
    [Header("Referencias")]
    public VideoPlayer videoPlayer;
    public RawImage videoDisplay;
    public GameObject videoPanel;
    public Camera videoCamera; // Cámara específica para el video

    [Header("Configuración")]
    public KeyCode skipKey = KeyCode.Return;

    // Evento para notificar cuando el video termina
    public event Action OnVideoFinished;

    private bool isPlaying = false;
    private bool canSkip = false;

    void Start()
    {
        // Asegurarse de que hay una cámara activa
        EnsureActiveCamera();

        // Configurar el video player
        if (videoPlayer != null && videoDisplay != null)
        {
            videoPlayer.targetTexture = new RenderTexture((int)videoDisplay.rectTransform.rect.width,
                                                         (int)videoDisplay.rectTransform.rect.height, 24);
            videoDisplay.texture = videoPlayer.targetTexture;

            // Configurar el evento de finalización
            videoPlayer.loopPointReached += OnVideoFinishedInternal;
        }

        StartVideo();
    }

    void Update()
    {
        if (canSkip && Input.GetKeyDown(skipKey))
        {
            SkipVideo();
        }
    }

    void EnsureActiveCamera()
    {
        // Si no se asignó una cámara específica, buscar una o crear una
        if (videoCamera == null)
        {
            videoCamera = Camera.main;

            if (videoCamera == null)
            {
                // Buscar cualquier cámara en la escena
                Camera[] cameras = FindObjectsOfType<Camera>();
                if (cameras.Length > 0)
                {
                    videoCamera = cameras[0];
                }
                else
                {
                    // Crear una cámara si no hay ninguna
                    GameObject cameraObj = new GameObject("VideoCamera");
                    videoCamera = cameraObj.AddComponent<Camera>();
                    videoCamera.tag = "MainCamera";
                }
            }
        }

        // Asegurarse de que la cámara esté activa
        if (videoCamera != null)
        {
            videoCamera.gameObject.SetActive(true);
        }
    }

    void StartVideo()
    {
        if (videoPlayer == null)
        {
            FinishVideo();
            return;
        }

        isPlaying = true;
        canSkip = true;

        // Activar el panel y la cámara
        if (videoPanel != null)
        {
            videoPanel.SetActive(true);
        }

        if (videoCamera != null)
        {
            videoCamera.gameObject.SetActive(true);
        }

        videoPlayer.Play();
        Debug.Log("Reproduciendo video... (Presiona Enter para saltar)");
    }

    public void SkipVideo()
    {
        if (!isPlaying) return;

        Debug.Log("Video saltado");
        FinishVideo();
    }

    void OnVideoFinishedInternal(VideoPlayer vp)
    {
        if (isPlaying)
        {
            Debug.Log("Video finalizado naturalmente");
            FinishVideo();
        }
    }

    void FinishVideo()
    {
        if (!isPlaying) return;

        isPlaying = false;
        canSkip = false;

        // Detener el video
        if (videoPlayer != null)
        {
            videoPlayer.Stop();
        }

        // Desactivar el panel
        if (videoPanel != null)
        {
            videoPanel.SetActive(false);
        }

        // Notificar que el video terminó
        OnVideoFinished?.Invoke();

        Debug.Log("Animación de video completada");
    }

    void OnDestroy()
    {
        // Limpiar eventos
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinishedInternal;
        }
    }
}