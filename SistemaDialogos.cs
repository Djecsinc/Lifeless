using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;

public class DepressionSymptomsManager : MonoBehaviour
{
    [Header("Referencias UI")]
    [SerializeField] private GameObject symptomsPanel; // Panel que contiene el texto
    [SerializeField] private Text symptomsText; // Text Legacy
    [SerializeField] private CanvasGroup panelCanvasGroup; // Para el fade out

    [Header("Configuración")]
    [SerializeField] private float minTimeBetweenPhrases = 10f; // Tiempo mínimo entre frases
    [SerializeField] private float maxTimeBetweenPhrases = 30f; // Tiempo máximo entre frases
    [SerializeField] private float displayTime = 2f; // Tiempo que se muestra el texto
    [SerializeField] private float fadeDuration = 1f; // Duración del fade out

    [Header("Frases sobre síntomas depresivos")]
    [SerializeField]
    private List<string> depressionSymptoms = new List<string>
    {
        "Tengo mucho sueño...",
        "No tengo energía para nada",
        "Todo me da igual",
        "Me siento vacío por dentro",
        "No encuentro placer en nada",
        "Me cuesta concentrarme",
        "Siento un peso enorme",
        "Todo me resulta demasiado",
        "Me siento solo incluso acompañado",
        "No valgo para nada",
        "El futuro parece negro",
        "Me levanto cansado",
        "Las lágrimas vienen solas",
        "Siento que soy una carga",
        "Mi mente está en blanco",
        "Hablo y me muevo más lento",
        "Duelo todo el cuerpo",
        "La comida no tiene sabor",
        "Me cuesta dormir",
        "Me despierto demasiado temprano"
    };

    private bool isShowingText = false;
    private Coroutine currentCoroutine;

    private void Start()
    {
        // Asegurarse de que el panel esté desactivado al inicio
        if (symptomsPanel != null)
            symptomsPanel.SetActive(false);

        // Obtener o agregar CanvasGroup si no existe
        if (panelCanvasGroup == null && symptomsPanel != null)
        {
            panelCanvasGroup = symptomsPanel.GetComponent<CanvasGroup>();
            if (panelCanvasGroup == null)
            {
                panelCanvasGroup = symptomsPanel.AddComponent<CanvasGroup>();
            }
        }

        // Iniciar el sistema de frases
        StartSymptomsSystem();
    }

    private void StartSymptomsSystem()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);

        currentCoroutine = StartCoroutine(SymptomsCycle());
    }

    private IEnumerator SymptomsCycle()
    {
        while (true)
        {
            // Esperar un tiempo aleatorio entre frases
            float waitTime = Random.Range(minTimeBetweenPhrases, maxTimeBetweenPhrases);
            yield return new WaitForSeconds(waitTime);

            // Mostrar una frase aleatoria
            if (!isShowingText && depressionSymptoms.Count > 0)
            {
                ShowRandomSymptom();
            }
        }
    }

    private void ShowRandomSymptom()
    {
        isShowingText = true;

        // Seleccionar frase aleatoria
        int randomIndex = Random.Range(0, depressionSymptoms.Count);
        string randomSymptom = depressionSymptoms[randomIndex];

        // Configurar el texto
        if (symptomsText != null)
            symptomsText.text = randomSymptom;

        // Activar el panel
        if (symptomsPanel != null)
            symptomsPanel.SetActive(true);

        // Reiniciar opacidad
        if (panelCanvasGroup != null)
            panelCanvasGroup.alpha = 1f;

        // Iniciar secuencia de mostrar y ocultar
        StartCoroutine(DisplayAndHideSymptom());
    }

    private IEnumerator DisplayAndHideSymptom()
    {
        // Esperar el tiempo de visualización
        yield return new WaitForSeconds(displayTime);

        // Hacer fade out si hay CanvasGroup
        if (panelCanvasGroup != null && fadeDuration > 0)
        {
            float timer = 0f;
            float startAlpha = panelCanvasGroup.alpha;

            while (timer < fadeDuration)
            {
                timer += Time.deltaTime;
                float progress = timer / fadeDuration;
                panelCanvasGroup.alpha = Mathf.Lerp(startAlpha, 0f, progress);
                yield return null;
            }
        }

        // Desactivar el panel
        if (symptomsPanel != null)
            symptomsPanel.SetActive(false);

        // Restaurar opacidad para la próxima vez
        if (panelCanvasGroup != null)
            panelCanvasGroup.alpha = 1f;

        isShowingText = false;
    }

    [Header("Opciones Avanzadas")]
    [SerializeField] private bool avoidRepeating = true; // Evitar repetir frases consecutivas
    private int lastIndex = -1;

    private string GetRandomSymptom()
    {
        if (depressionSymptoms.Count == 0)
            return "";

        if (depressionSymptoms.Count == 1)
            return depressionSymptoms[0];

        int randomIndex;

        if (avoidRepeating)
        {
            // Asegurarse de no repetir la misma frase consecutiva
            do
            {
                randomIndex = Random.Range(0, depressionSymptoms.Count);
            } while (randomIndex == lastIndex && depressionSymptoms.Count > 1);

            lastIndex = randomIndex;
        }
        else
        {
            randomIndex = Random.Range(0, depressionSymptoms.Count);
        }

        return depressionSymptoms[randomIndex];
    }

    // Métodos públicos para control desde otros scripts
    public void PauseSymptoms()
    {
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            currentCoroutine = null;
        }

        // Si hay un texto mostrándose, ocultarlo
        if (isShowingText)
        {
            StopAllCoroutines();
            if (symptomsPanel != null)
                symptomsPanel.SetActive(false);
            isShowingText = false;
        }
    }

    public void ResumeSymptoms()
    {
        if (currentCoroutine == null)
        {
            StartSymptomsSystem();
        }
    }

    public void SetPhraseTiming(float newMinTime, float newMaxTime)
    {
        minTimeBetweenPhrases = Mathf.Max(0.1f, newMinTime);
        maxTimeBetweenPhrases = Mathf.Max(minTimeBetweenPhrases + 0.1f, newMaxTime);

        // Reiniciar con los nuevos tiempos
        if (currentCoroutine != null)
        {
            StopCoroutine(currentCoroutine);
            StartSymptomsSystem();
        }
    }

    public void AddCustomSymptom(string newSymptom)
    {
        if (!string.IsNullOrEmpty(newSymptom) && !depressionSymptoms.Contains(newSymptom))
        {
            depressionSymptoms.Add(newSymptom);
        }
    }

    public void ClearCurrentSymptom()
    {
        if (isShowingText)
        {
            StopAllCoroutines();
            if (symptomsPanel != null)
                symptomsPanel.SetActive(false);
            isShowingText = false;
        }
    }

    private void OnDestroy()
    {
        if (currentCoroutine != null)
            StopCoroutine(currentCoroutine);
    }
}