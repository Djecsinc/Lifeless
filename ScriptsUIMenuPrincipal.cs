using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ScriptsUIMenuPrincipal : MonoBehaviour
{
    [Header("Paneles del Menú")]
    public GameObject panelMenuPrincipal;
    public GameObject panelAjustes;
    public GameObject panelSalir;
    public GameObject panelCargarPartida; // Nuevo panel añadido

    [Header("Botones Menú Principal")]
    public Button botonAjustes;
    public Button botonSalir;
    public Button botonCargarPartida; // Nuevo botón añadido

    [Header("Botones Menú Ajustes")]
    public Button botonVolverAjustes;

    [Header("Botones Panel Cargar Partida")]
    public Button botonVolverCargarPartida; // Nuevo botón añadido

    [Header("Botones Panel Salir")]
    public Button botonConfirmarSalir;
    public Button botonCancelarSalir;

    [Header("Configuración de Animaciones")]
    public float duracionAnimacion = 0.5f;
    public float escalaInicial = 0.8f;
    public float escalaFinal = 1f;
    public LeanTweenType easeEntrada = LeanTweenType.easeOutBack;
    public LeanTweenType easeSalida = LeanTweenType.easeInBack;

    public void OnPartidaCargada()
    {
        PlayerPrefs.SetInt("EsPartidaCargada", 1); // 1 = true
        PlayerPrefs.Save();
        Debug.Log("Estado de partida guardado");
    }
    
    public void OnNuevaPartida()
    {
        PlayerPrefs.SetInt("EsPartidaCargada", 0); // 0 = false
        PlayerPrefs.Save();
        Debug.Log("Estado de nueva partida guardado");
    }

    private void Start()
    {
        // Configurar estado inicial
        MostrarMenuPrincipal();

        // Asignar eventos a los botones del menú principal
        botonAjustes.onClick.AddListener(MostrarAjustes);
        botonSalir.onClick.AddListener(MostrarPanelSalir);
        botonCargarPartida.onClick.AddListener(MostrarCargarPartida);

        // Asignar eventos a los botones del panel de ajustes
        botonVolverAjustes.onClick.AddListener(MostrarMenuPrincipal);

        // Asignar eventos a los botones del panel cargar partida
        botonVolverCargarPartida.onClick.AddListener(MostrarMenuPrincipal);

        // Asignar eventos a los botones del panel de salir
        botonConfirmarSalir.onClick.AddListener(SalirDelJuego);
        botonCancelarSalir.onClick.AddListener(MostrarMenuPrincipal);
    }

    // Método para mostrar el menú principal
    public void MostrarMenuPrincipal()
    {
        OcultarTodosLosPaneles();
        panelMenuPrincipal.SetActive(true);
        AnimarEntrada(panelMenuPrincipal);
    }

    // Método para mostrar el menú de ajustes
    public void MostrarAjustes()
    {
        OcultarTodosLosPaneles();
        panelAjustes.SetActive(true);
        AnimarEntrada(panelAjustes);
    }

    // Método para mostrar el panel de cargar partida
    public void MostrarCargarPartida()
    {
        OcultarTodosLosPaneles();
        panelCargarPartida.SetActive(true);
        AnimarEntrada(panelCargarPartida);

        // Aquí puedes añadir lógica para cargar las partidas disponibles
        CargarListaPartidas();
    }

    // Método para mostrar el panel de confirmación de salida
    public void MostrarPanelSalir()
    {
        OcultarTodosLosPaneles();
        panelSalir.SetActive(true);
        AnimarEntrada(panelSalir);
    }

    // Método para salir del juego
    public void SalirDelJuego()
    {
        Debug.Log("Saliendo del juego...");

        // Animación de salida antes de cerrar
        AnimarSalida(panelSalir, () =>
        {
#if UNITY_EDITOR
            // Si estamos en el editor, detener la reproducción
            UnityEditor.EditorApplication.isPlaying = false;
#else
            // Si estamos en build, cerrar la aplicación
            Application.Quit();
#endif
        });
    }

    // Método para ocultar todos los paneles
    private void OcultarTodosLosPaneles()
    {
        panelMenuPrincipal.SetActive(false);
        panelAjustes.SetActive(false);
        panelSalir.SetActive(false);
        panelCargarPartida.SetActive(false);
    }

    // Método para cargar la lista de partidas (puedes personalizar esto)
    private void CargarListaPartidas()
    {
        Debug.Log("Cargando lista de partidas...");
    }

    public void CargarPartida(int indicePartida)
    {
        Debug.Log("Cargando partida: " + indicePartida);
    }

    private void AnimarEntrada(GameObject panel)
    {
        CanvasGroup canvasGroup = ObtenerCanvasGroup(panel);
        RectTransform rectTransform = panel.GetComponent<RectTransform>();

        // Configurar para animación de entrada
        rectTransform.localScale = Vector3.one * escalaInicial;
        canvasGroup.alpha = 0f;

        // Animación simultánea de escala y fade in
        LeanTween.alphaCanvas(canvasGroup, 1f, duracionAnimacion).setEase(easeEntrada);
        LeanTween.scale(panel, Vector3.one * escalaFinal, duracionAnimacion)
                 .setEase(easeEntrada);
    }

    private void AnimarSalida(GameObject panel, System.Action onComplete)
    {
        CanvasGroup canvasGroup = ObtenerCanvasGroup(panel);

        // Animación simultánea de escala y fade out
        LeanTween.alphaCanvas(canvasGroup, 0f, duracionAnimacion).setEase(easeSalida);
        LeanTween.scale(panel, Vector3.one * escalaInicial, duracionAnimacion)
                 .setEase(easeSalida)
                 .setOnComplete(onComplete);
    }

    private CanvasGroup ObtenerCanvasGroup(GameObject panel)
    {
        CanvasGroup canvasGroup = panel.GetComponent<CanvasGroup>();
        if (canvasGroup == null)
        {
            canvasGroup = panel.AddComponent<CanvasGroup>();
        }
        return canvasGroup;
    }

    // Método para animar botones
    public void AnimarBoton(GameObject boton)
    {
        LeanTween.scale(boton, Vector3.one * 1.1f, 0.1f)
                 .setEase(LeanTweenType.easeOutQuad)
                 .setOnComplete(() =>
                 {
                     LeanTween.scale(boton, Vector3.one, 0.1f)
                              .setEase(LeanTweenType.easeInQuad);
                 });
    }

    // Manejar la tecla Escape
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (panelAjustes.activeInHierarchy)
            {
                MostrarMenuPrincipal();
            }
            else if (panelSalir.activeInHierarchy)
            {
                MostrarMenuPrincipal();
            }
            else if (panelCargarPartida.activeInHierarchy)
            {
                MostrarMenuPrincipal();
            }
            else
            {
                MostrarPanelSalir();
            }
        }
    }

    // Limpiar eventos cuando se destruye el objeto
    void OnDestroy()
    {
        if (botonAjustes != null)
            botonAjustes.onClick.RemoveListener(MostrarAjustes);

        if (botonSalir != null)
            botonSalir.onClick.RemoveListener(MostrarPanelSalir);

        if (botonCargarPartida != null)
            botonCargarPartida.onClick.RemoveListener(MostrarCargarPartida);

        if (botonVolverAjustes != null)
            botonVolverAjustes.onClick.RemoveListener(MostrarMenuPrincipal);

        if (botonVolverCargarPartida != null)
            botonVolverCargarPartida.onClick.RemoveListener(MostrarMenuPrincipal);

        if (botonConfirmarSalir != null)
            botonConfirmarSalir.onClick.RemoveListener(SalirDelJuego);

        if (botonCancelarSalir != null)
            botonCancelarSalir.onClick.RemoveListener(MostrarMenuPrincipal);
    }
}