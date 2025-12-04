using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScriptMouseSeguimiento : MonoBehaviour
{
    [Header("Configuración de Seguimiento")]
    public bool seguirEnX = true;
    public float sensibilidad = 2f;
    public float suavizado = 5f;
    public float delay = 0.3f;

    [Header("Restricciones de Rotación")]
    public float anguloMinimo = -30f;
    public float anguloMaximo = 30f;
    public float margenBorde = 0.1f;

    [Header("Debug")]
    public bool debugBordes = false;

    private Vector2 posicionMouse;
    private Vector2 posicionObjetivo;
    private Vector2 velocidadActual;
    private float rotacionXActual;

    void Start()
    {
        rotacionXActual = transform.localEulerAngles.y;
        posicionObjetivo = Vector2.zero;
        velocidadActual = Vector2.zero;
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        ProcesarInputMouse();
        AplicarRotacionSuavizada();
    }

    void ProcesarInputMouse()
    {
        Vector2 posicionMouseNormalizada = new Vector2(
            Input.mousePosition.x / Screen.width,
            Input.mousePosition.y / Screen.height
        );

        if (!EstaEnBordePantalla(posicionMouseNormalizada))
        {
            Vector2 movimiento = new Vector2(0f, 0f);

            if (seguirEnX)
            {
                // Mapear posición X del mouse a rotación horizontal
                float centroX = 0.5f;
                float distanciaDelCentroX = posicionMouseNormalizada.x - centroX;

                movimiento.x = distanciaDelCentroX * sensibilidad;
            }

            posicionObjetivo = Vector2.Lerp(posicionObjetivo, movimiento, Time.deltaTime / delay);
        }
        else
        {
            posicionObjetivo = Vector2.Lerp(posicionObjetivo, Vector2.zero, Time.deltaTime * 2f);
        }
    }

    bool EstaEnBordePantalla(Vector2 posicionNormalizada)
    {
        return posicionNormalizada.x <= margenBorde ||
               posicionNormalizada.x >= (1f - margenBorde) ||
               posicionNormalizada.y <= margenBorde ||
               posicionNormalizada.y >= (1f - margenBorde);
    }

    void AplicarRotacionSuavizada()
    {
        Vector2 movimientoSuavizado = Vector2.SmoothDamp(
            Vector2.zero,
            posicionObjetivo,
            ref velocidadActual,
            suavizado * Time.deltaTime
        );

        // Ahora aplicamos rotación en X (eje horizontal)
        if (seguirEnX)
        {
            rotacionXActual += movimientoSuavizado.x;
            rotacionXActual = Mathf.Clamp(rotacionXActual, anguloMinimo, anguloMaximo);
        }

        // Aplicar la rotación horizontal a la cámara
        transform.localEulerAngles = new Vector3(
            transform.localEulerAngles.x,
            seguirEnX ? rotacionXActual : transform.localEulerAngles.y,
            transform.localEulerAngles.z
        );
    }

    public void SetSensibilidad(float nuevaSensibilidad)
    {
        sensibilidad = Mathf.Clamp(nuevaSensibilidad, 0.1f, 10f);
    }

    public void SetSuavizado(float nuevoSuavizado)
    {
        suavizado = Mathf.Clamp(nuevoSuavizado, 0.1f, 10f);
    }

    public void SetDelay(float nuevoDelay)
    {
        delay = Mathf.Clamp(nuevoDelay, 0.1f, 2f);
    }

    public void ResetRotacion()
    {
        rotacionXActual = 0f;
        posicionObjetivo = Vector2.zero;
        velocidadActual = Vector2.zero;
    }
}
