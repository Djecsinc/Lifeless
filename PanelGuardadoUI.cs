using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.SceneManagement;

public class PanelGuardadoUI : MonoBehaviour
{
    [Header("Referencias de Botones")]
    public Button[] botonesRanuras = new Button[4];
    public Text[] textosRanuras = new Text[4]; // Text Legacy, no TextMeshPro

    [Header("Panel Principal")]
    public GameObject panelGuardado;

    private void Start()
    {
        // Intentar asignar referencias automáticamente si están vacías
        if (!VerificarReferenciasAsignadas())
        {
            BuscarReferenciasAutomaticamente();
        }

        // Configurar listeners para los botones
        for (int i = 0; i < botonesRanuras.Length; i++)
        {
            if (botonesRanuras[i] != null)
            {
                int index = i;
                botonesRanuras[i].onClick.AddListener(() => OnBotonRanuraClickeado(index));
            }
        }

        // Actualizar la visualización inicial
        ActualizarVisualizacionRanuras();
    }

    private bool VerificarReferenciasAsignadas()
    {
        bool todosAsignados = true;

        for (int i = 0; i < botonesRanuras.Length; i++)
        {
            if (botonesRanuras[i] == null)
            {
                Debug.LogError($"Botón {i} no asignado en el Inspector");
                todosAsignados = false;
            }
        }

        for (int i = 0; i < textosRanuras.Length; i++)
        {
            if (textosRanuras[i] == null)
            {
                Debug.LogError($"Texto {i} no asignado en el Inspector");
                todosAsignados = false;
            }
        }

        return todosAsignados;
    }

    private void BuscarReferenciasAutomaticamente()
    {
        Debug.Log("Buscando referencias automáticamente...");

        // Buscar todos los botones en el panel
        Button[] todosBotones = panelGuardado.GetComponentsInChildren<Button>();
        Text[] todosTextos = panelGuardado.GetComponentsInChildren<Text>();

        // Intentar asignar por orden o por nombre
        for (int i = 0; i < 4; i++)
        {
            if (botonesRanuras[i] == null && i < todosBotones.Length)
            {
                botonesRanuras[i] = todosBotones[i];
                Debug.Log($"Asignado botón automáticamente: {todosBotones[i].name}");
            }

            if (textosRanuras[i] == null && i < todosTextos.Length)
            {
                textosRanuras[i] = todosTextos[i];
                Debug.Log($"Asignado texto automáticamente: {todosTextos[i].name}");
            }
        }
    }

    public void MostrarPanel()
    {
        panelGuardado.SetActive(true);
        ActualizarVisualizacionRanuras();
    }

    public void OcultarPanel()
    {
        panelGuardado.SetActive(false);
    }

    private void ActualizarVisualizacionRanuras()
    {
        for (int i = 0; i < 4; i++)
        {
            ActualizarBotonRanura(i);
        }
    }

    private void ActualizarBotonRanura(int indexRanura)
    {
        if (ControladorDatosJuego.Instance == null)
        {
            Debug.LogError("No se encontró el ControladorDatosJuego");
            return;
        }

        // Verificar si los componentes existen
        if (botonesRanuras[indexRanura] == null || textosRanuras[indexRanura] == null)
        {
            Debug.LogError($"Componentes faltantes para ranura {indexRanura}");
            return;
        }

        // Verificar si existe partida guardada
        bool existePartida = ControladorDatosJuego.Instance.ExistePartida(indexRanura);

        if (existePartida)
        {
            // Obtener datos de la partida
            DatosPartida datos = ControladorDatosJuego.Instance.GetDatosPartida(indexRanura);

            if (datos != null && !datos.estaVacio)
            {
                // RANURA CON DATOS - Mostrar información
                textosRanuras[indexRanura].text = FormatearInfoPartida(datos);
                botonesRanuras[indexRanura].interactable = true;

                // Cambiar color para indicar que tiene datos
                CambiarColorBoton(botonesRanuras[indexRanura], Color.green);
            }
            else
            {
                // Datos corruptos o vacíos
                textosRanuras[indexRanura].text = "Datos corruptos\nRanura " + (indexRanura + 1);
                botonesRanuras[indexRanura].interactable = false;
                CambiarColorBoton(botonesRanuras[indexRanura], Color.red);
            }
        }
        else
        {
            // RANURA VACÍA
            textosRanuras[indexRanura].text = "Ranura " + (indexRanura + 1) + "\nVACÍA";
            botonesRanuras[indexRanura].interactable = false;
            CambiarColorBoton(botonesRanuras[indexRanura], Color.gray);
        }
    }

    private string FormatearInfoPartida(DatosPartida datos)
    {
        return "Ranura " + (datos.slotIndex + 1) + "\n" +
               "Escena: " + ObtenerNombreLindoEscena(datos.nombreEscena) + "\n" +
               "Guardado: " + datos.fechaGuardado.ToString("dd/MM HH:mm");
    }

    private string ObtenerNombreLindoEscena(string nombreEscena)
    {
        // Convierte nombres de escena técnicos a nombres bonitos
        switch (nombreEscena)
        {
            case "Level1": return "Nivel 1";
            case "Level2": return "Nivel 2";
            case "MainMenu": return "Menú Principal";
            case "Village": return "Aldea";
            default: return nombreEscena;
        }
    }

    private void CambiarColorBoton(Button boton, Color color)
    {
        ColorBlock colores = boton.colors;
        colores.normalColor = color;
        colores.highlightedColor = new Color(color.r * 1.2f, color.g * 1.2f, color.b * 1.2f);
        colores.pressedColor = new Color(color.r * 0.8f, color.g * 0.8f, color.b * 0.8f);
        colores.disabledColor = color * 0.5f;
        boton.colors = colores;
    }

    private void OnBotonRanuraClickeado(int indexRanura)
    {
        if (ControladorDatosJuego.Instance == null) return;

        // Verificar que realmente tenga datos
        if (!ControladorDatosJuego.Instance.ExistePartida(indexRanura))
        {
            Debug.LogWarning($"Intento de cargar ranura {indexRanura + 1} vacía");
            return;
        }

        Debug.Log($"Cargando partida de ranura {indexRanura + 1}");

        // Cargar la partida
        ControladorDatosJuego.Instance.CargarDatos(indexRanura);

        // Opcional: Ocultar el panel después de cargar
        OcultarPanel();
    }

    // Método público para forzar actualización
    public void ForzarActualizacion()
    {
        ActualizarVisualizacionRanuras();
    }
}