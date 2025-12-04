using UnityEngine;
using UnityEngine.Video;
using UnityEngine.UI;
using System.Collections.Generic;

public class ObjetoClave : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject videoPanel; // Panel que contiene el RawImage
    [SerializeField] private RawImage rawImage; // Componente RawImage para mostrar el video
    [SerializeField] private VideoPlayer videoPlayer; // Componente VideoPlayer
    [SerializeField] private string playerTag = "Player"; // Tag del jugador

    [Header("Configuración")]
    [SerializeField] private KeyCode interactKey = KeyCode.E; // Tecla para interactuar
    [SerializeField] private bool destroyAfterInteraction = false; // Destruir objeto después de interactuar

    private bool playerInRange = false;
    private bool hasInteracted = false;

    private void Start()
    {
        // Desactivar el panel al inicio
        if (videoPanel != null)
            videoPanel.SetActive(false);

        // Configurar el VideoPlayer
        if (videoPlayer != null)
        {
            videoPlayer.playOnAwake = false;
            videoPlayer.loopPointReached += OnVideoFinished;

            // Asignar la textura del video al RawImage
            if (rawImage != null)
            {
                rawImage.texture = videoPlayer.texture;
            }
        }
    }

    private void Update()
    {
        // Verificar si el jugador está en rango y presiona la tecla de interacción
        if (playerInRange && !hasInteracted && Input.GetKeyDown(interactKey))
        {
            StartVideo();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = true;

            Debug.Log("Presiona " + interactKey + " para interactuar");
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(playerTag))
        {
            playerInRange = false;
        }
    }

    private void StartVideo()
    {
        hasInteracted = true;

        // Activar el panel
        if (videoPanel != null)
        {
            videoPanel.SetActive(true);
        }

        // Reproducir el video
        if (videoPlayer != null)
        {
            videoPlayer.Play();
        }

        Debug.Log("Reproduciendo video...");
    }

    private void OnVideoFinished(VideoPlayer vp)
    {
        // Desactivar el panel
        if (videoPanel != null)
        {
            videoPanel.SetActive(false);
        }

        // Destruir el objeto si está configurado
        if (destroyAfterInteraction)
        {
            Destroy(gameObject);
        }

        Debug.Log("Video finalizado. Jugador puede moverse nuevamente.");
    }

    private void OnDestroy()
    {
        // Limpiar suscripción al evento
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
        }
    }
}