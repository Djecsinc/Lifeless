using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class InspectionManager : MonoBehaviour
{
    public Camera playerCamera;
    public float inspectMaxDistance = 2f;
    public KeyCode inspectKey = KeyCode.E;

    [Header("Inspect Controls")]
    public float rotationSpeed = 400f;
    public float zoomSpeed = 1.5f;

    [Header("Zoom FOV Limits")]
    public float minFOV = 20f;
    public float maxFOV = 60f;

    [Header("Initial Settings")]
    public float initialInspectDistance = 1.0f;
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip clipInteraccion;

    [Header("References")]
    public FirstPersonController1 playerController;

    // Internos
    private GameObject currentOriginal;
    private GameObject currentClone;
    private Transform inspectAnchor;
    private bool isInspecting = false;
    private Vector2 currentRotation;

    private float originalFOV;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera == null)
        {
            Debug.LogError("⚠️ No se encontró la cámara principal. Agrega MainCamera.");
            return;
        }

        originalFOV = playerCamera.fieldOfView;
        CrearOActualizarAnchor();
    }

    void OnEnable()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera == null)
        {
            StartCoroutine(ReintentarAsignarCamara());
            return;
        }

        CrearOActualizarAnchor();
    }

    void Awake()
    {
        DontDestroyOnLoad(gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
            CrearOActualizarAnchor();
        }
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    IEnumerator ReintentarAsignarCamara()
    {
        yield return new WaitForSeconds(0.1f);

        if (playerCamera == null)
            playerCamera = Camera.main;

        if (playerCamera != null)
            CrearOActualizarAnchor();
    }

    void CrearOActualizarAnchor()
    {
        if (playerCamera == null) return;

        if (inspectAnchor == null)
            inspectAnchor = new GameObject("InspectAnchor").transform;

        inspectAnchor.SetParent(playerCamera.transform, false);
        inspectAnchor.localPosition = new Vector3(0f, 0f, initialInspectDistance);
        inspectAnchor.localRotation = Quaternion.identity;
        inspectAnchor.gameObject.SetActive(true);
    }

    void Update()
    {
        if (isInspecting)
        {
            UpdateInspecting();

            if (Input.GetKeyDown(inspectKey) || Input.GetKeyDown(KeyCode.Escape))
                EndInspect();
            return;
        }

        // Raycast detección
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, inspectMaxDistance))
        {
            if (hit.collider.gameObject.CompareTag("Inspectable"))
            {
                if (Input.GetKeyDown(inspectKey))
                    StartInspect(hit.collider.gameObject);
            }
        }
    }

    void StartInspect(GameObject original)
    {
        ActivarObjeto();
        currentOriginal = original;

        // Crear versión ligera
        MeshFilter mf = original.GetComponent<MeshFilter>();
        MeshRenderer mr = original.GetComponent<MeshRenderer>();

        if (mf != null && mr != null)
        {
            currentClone = new GameObject(original.name + "_inspect");
            var mfClone = currentClone.AddComponent<MeshFilter>();
            mfClone.mesh = mf.sharedMesh;
            var mrClone = currentClone.AddComponent<MeshRenderer>();
            mrClone.materials = mr.sharedMaterials;
        }
        else
        {
            // Fallback instanciado
            currentClone = Instantiate(original);
            foreach (var col in currentClone.GetComponentsInChildren<Collider>()) Destroy(col);
            foreach (var rb in currentClone.GetComponentsInChildren<Rigidbody>()) Destroy(rb);
        }

        // Colocar la copia
        currentClone.transform.SetParent(inspectAnchor, false);
        currentClone.transform.localPosition = Vector3.zero;
        currentClone.transform.localRotation = Quaternion.identity;
        currentClone.transform.localScale = original.transform.lossyScale;

        // CENTRAR AUTOMÁTICAMENTE CON BOUNDS
        CentrarEnAnchor(currentClone);

        // Ocultar original
        currentOriginal.SetActive(false);

        // Bloquear control del jugador
        if (playerController != null) playerController.enabled = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        isInspecting = true;
        currentRotation = Vector2.zero;

        // Guardar FOV original
        originalFOV = playerCamera.fieldOfView;
    }

    void UpdateInspecting()
    {
        // Rotación del objeto
        if (Input.GetMouseButton(0) && currentClone != null)
        {
            float mx = Input.GetAxis("Mouse X");
            float my = Input.GetAxis("Mouse Y");

            currentRotation.y += mx * rotationSpeed * Time.deltaTime;
            currentRotation.x -= my * rotationSpeed * Time.deltaTime;
            currentRotation.x = Mathf.Clamp(currentRotation.x, -90f, 90f);

            currentClone.transform.localRotation = Quaternion.Euler(currentRotation.x, currentRotation.y, 0f);
        }

        // ZOOM usando FOV
        float scroll = Input.GetAxis("Mouse ScrollWheel");

        if (Mathf.Abs(scroll) > 0.0001f)
        {
            playerCamera.fieldOfView -= scroll * zoomSpeed * 10f;
            playerCamera.fieldOfView = Mathf.Clamp(playerCamera.fieldOfView, minFOV, maxFOV);
        }
    }

    void EndInspect()
    {
        if (currentClone != null) Destroy(currentClone);
        if (currentOriginal != null) currentOriginal.SetActive(true);

        if (playerController != null) playerController.enabled = true;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Restaurar FOV original
        playerCamera.fieldOfView = originalFOV;

        isInspecting = false;
        currentOriginal = null;
        currentClone = null;
    }

    void OnGUI()
    {
        if (isInspecting)
        {
            GUI.Label(new Rect(20, 10, 600, 20), "Inspeccionando: " + currentOriginal.name);
            GUI.Label(new Rect(20, 30, 600, 20), "Click izq: Rotar | Rueda: Zoom | E / Esc: Salir");
        }
    }

    public void ActivarObjeto()
    {
        if (audioSource != null && clipInteraccion != null)
            audioSource.PlayOneShot(clipInteraccion);
    }


    void CentrarEnAnchor(GameObject clone)
    {
        Renderer rend = clone.GetComponentInChildren<Renderer>();
        if (rend == null) return;

        Bounds b = rend.bounds;
        Vector3 centro = b.center;
        Vector3 localCenter = clone.transform.InverseTransformPoint(centro);

        clone.transform.localPosition -= localCenter;
    }
}
