using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MenuPausa : MonoBehaviour
{
    [Header("Panel de pausa")]
    public GameObject pausePanel;

    [Header("Botones de guardar")]
    public Button[] saveButtons; // Array de botones desde el inspector
    public Text[] saveButtonTexts; // Array de textos desde el inspector

    private GameObject player;
    private MonoBehaviour playerMovementScript;
    public bool isPaused = false;

    // Array para guardar los textos originales de cada botón
    private string[] originalButtonTexts;

    void Start()
    {
        // Busca al jugador por tag
        player = GameObject.FindGameObjectWithTag("Player");

        if (player != null)
        {
            playerMovementScript = player.GetComponent<MonoBehaviour>();
        }

        if (pausePanel != null)
            pausePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Inicializa el array de textos originales
        if (saveButtonTexts != null && saveButtonTexts.Length > 0)
        {
            originalButtonTexts = new string[saveButtonTexts.Length];
            for (int i = 0; i < saveButtonTexts.Length; i++)
            {
                if (saveButtonTexts[i] != null)
                {
                    originalButtonTexts[i] = saveButtonTexts[i].text;
                }
            }
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
                ResumeGame();
            else
                PauseGame();
        }
    }

    void PauseGame()
    {
        isPaused = true;
        if (pausePanel != null)
            pausePanel.SetActive(true);

        Time.timeScale = 0f;

        if (playerMovementScript != null)
            playerMovementScript.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void ResumeGame()
    {
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Time.timeScale = 1f;

        if (playerMovementScript != null)
            playerMovementScript.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Método para guardar partida con animación - versión con índice
    public void GuardarPartida(int botonIndex)
    {
        if (saveButtons == null || saveButtonTexts == null ||
            botonIndex < 0 || botonIndex >= saveButtons.Length ||
            botonIndex >= saveButtonTexts.Length)
        {
            Debug.LogError("Índice de botón inválido o arrays no asignados");
            return;
        }

        if (saveButtons[botonIndex] != null && saveButtonTexts[botonIndex] != null)
        {
            // Desactiva el botón temporalmente para evitar múltiples clicks
            saveButtons[botonIndex].interactable = false;

            // Guarda el texto original si no se ha guardado antes
            if (originalButtonTexts == null || string.IsNullOrEmpty(originalButtonTexts[botonIndex]))
            {
                originalButtonTexts[botonIndex] = saveButtonTexts[botonIndex].text;
            }

            // Animación del botón con LeanTween
            LeanTween.scale(saveButtons[botonIndex].gameObject, new Vector3(1.2f, 1.2f, 1.2f), 0.3f)
                .setEase(LeanTweenType.easeOutBack)
                .setIgnoreTimeScale(true);

            // Cambia el texto inmediatamente
            saveButtonTexts[botonIndex].text = "¡PARTIDA GUARDADA!";

            // Inicia la corrutina para restaurar después de 2 segundos
            StartCoroutine(RestaurarTextoBoton(botonIndex));
        }

        // Aquí va tu lógica para guardar la partida
        Debug.Log($"Partida guardada desde botón {botonIndex}!");
    }

    IEnumerator RestaurarTextoBoton(int botonIndex)
    {
        // Espera 2 segundos (usa WaitForSecondsRealtime porque puede estar en pausa)
        yield return new WaitForSecondsRealtime(2f);

        // Animación para volver al tamaño original
        LeanTween.scale(saveButtons[botonIndex].gameObject, Vector3.one, 0.3f)
            .setEase(LeanTweenType.easeOutBack)
            .setIgnoreTimeScale(true);

        // Cambia el texto al nombre de la escena actual
        string nombreEscena = SceneManager.GetActiveScene().name;
        saveButtonTexts[botonIndex].text = nombreEscena;

        // Vuelve a activar el botón después de un pequeño delay
        yield return new WaitForSecondsRealtime(0.3f);
        saveButtons[botonIndex].interactable = true;
    }

    // Método alternativo que vuelve al texto original en lugar del nombre de la escena
    public void GuardarPartidaConTextoOriginal(int botonIndex)
    {
        if (saveButtons == null || saveButtonTexts == null ||
            botonIndex < 0 || botonIndex >= saveButtons.Length ||
            botonIndex >= saveButtonTexts.Length)
        {
            Debug.LogError("Índice de botón inválido o arrays no asignados");
            return;
        }

        if (saveButtons[botonIndex] != null && saveButtonTexts[botonIndex] != null)
        {
            saveButtons[botonIndex].interactable = false;

            // Animación
            LeanTween.scale(saveButtons[botonIndex].gameObject, new Vector3(1.2f, 1.2f, 1.2f), 0.3f)
                .setEase(LeanTweenType.easeOutBack)
                .setIgnoreTimeScale(true);

            saveButtonTexts[botonIndex].text = "¡PARTIDA GUARDADA!";

            StartCoroutine(RestaurarTextoOriginal(botonIndex));
        }

        Debug.Log($"Partida guardada desde botón {botonIndex}!");
    }

    IEnumerator RestaurarTextoOriginal(int botonIndex)
    {
        yield return new WaitForSecondsRealtime(2f);

        LeanTween.scale(saveButtons[botonIndex].gameObject, Vector3.one, 0.3f)
            .setEase(LeanTweenType.easeOutBack)
            .setIgnoreTimeScale(true);

        // Vuelve al texto original
        saveButtonTexts[botonIndex].text = originalButtonTexts[botonIndex];

        yield return new WaitForSecondsRealtime(0.3f);
        saveButtons[botonIndex].interactable = true;
    }

    // Método para animar todos los botones a la vez (si necesitas)
    public void GuardarEnTodosLosBotones()
    {
        for (int i = 0; i < saveButtons.Length; i++)
        {
            GuardarPartida(i);
        }
    }

    public void ExitToScene(int sceneId)
    {
        isPaused = false;
        Time.timeScale = 1f;
        StartCoroutine(LoadSceneAsync(sceneId));
    }

    public GameObject LoadScreen;
    public Slider Fill;
    public Text carga;

    IEnumerator LoadSceneAsync(int sceneId)
    {
        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneId);
        LoadScreen.SetActive(true);
        while (!operation.isDone)
        {
            float progressValue = Mathf.Clamp01(operation.progress / 0.9f);
            Fill.value = progressValue;
            carga.text = (progressValue * 100).ToString() + "%";
            yield return null;
        }
    }
}