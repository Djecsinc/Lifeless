using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class DetectorObjetosAgarrables : MonoBehaviour
{
    LayerMask mask;
    public float distancia = 1.5f;
    public Texture2D puntero;
    public GameObject TextDetect;
    public Shader highlightShader; // Shader para resaltar objetos
    [SerializeField] private float outlineFactor = 0.5f;


    GameObject ultimoReconocido = null;
    private Shader originalShader; // Para guardar el shader original
    private Material originalMaterial; // Para guardar el material original



    private void Start()
    {
        mask = LayerMask.GetMask("Raycast");
        TextDetect.SetActive(false);
    }

    private void Update()
    {
        RaycastHit hit;
        if (Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, distancia, mask))
        {
            Deselect();
            SelectedObject(hit.transform);
            if (hit.collider.tag == "Inspectable")
            {
                if (Input.GetKeyDown(KeyCode.E))
                {
                    hit.collider.transform.GetComponent<ObjetoAgarrable>().ActivarObjeto();
                }
            }
        }
        else
        {
            Deselect();
        }
    }

    void SelectedObject(Transform transform)
    {
        Renderer renderer = transform.GetComponent<Renderer>();
        originalMaterial = renderer.material;
        originalShader = renderer.material.shader;
        renderer.material.shader = highlightShader;

        // Ajustar el grosor según la escala del objeto
        /*float escalaPromedio = (transform.lossyScale.x + transform.lossyScale.y + transform.lossyScale.z) / 3f;
        renderer.material.SetFloat("_Outline", 0.01f * escalaPromedio);*/

        float escalaPromedio = (transform.lossyScale.x + transform.lossyScale.y + transform.lossyScale.z) / 3f;
        renderer.material.SetFloat("_OutlineWidth", outlineFactor * escalaPromedio);



        ultimoReconocido = transform.gameObject;
    }


    void Deselect()
    {
        if (ultimoReconocido)
        {
            // Restauramos el shader original
            Renderer renderer = ultimoReconocido.GetComponent<Renderer>();
            if (renderer != null && originalMaterial != null)
            {
                renderer.material.shader = originalShader;
            }

            ultimoReconocido = null;
        }
    }

    private void OnGUI()
    {
        Rect rect = new Rect(Screen.width / 2, Screen.height / 2, puntero.width, puntero.height);
        GUI.DrawTexture(rect, puntero);
        if (ultimoReconocido)
        {
            TextDetect.SetActive(true);
        }
        else
        {
            TextDetect.SetActive(false);
        }
    }


}