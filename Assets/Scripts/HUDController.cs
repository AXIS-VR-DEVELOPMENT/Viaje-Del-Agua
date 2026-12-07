using UnityEditor.EditorTools;
using UnityEngine;
using UnityEngine.UI;
using System;

public class HUDController : MonoBehaviour
{

    public float cameraFov=45f;
    public float maxDistance=10f;
    public Transform CameraTransform;
    
    public Camera cameraVR;

    public Image analisys;
    private Transform[] _objectsToSee;

    private Renderer objectRenderer;

    private RectTransform analisysTransform;
    private RectTransform canvasTransform;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private void Awake()
    {
        GameObject[] pivotGameObjects=GameObject.FindGameObjectsWithTag("Scannable");
        _objectsToSee = Array.ConvertAll(pivotGameObjects,go=>go.transform);
        analisysTransform = analisys.rectTransform;
        canvasTransform = analisys.canvas.GetComponent<RectTransform>();
    }
    void Update()
    {
       DetectObjectInRange();
    }
    private Vector3[] esquinas = new Vector3[8];
    public bool IsObjectOnFieldRange(Transform objectToSee)
    {
        Transform objectTransform = objectToSee.transform;
        Vector3 direction = (objectTransform.position - CameraTransform.position);
        Vector3 normalDirection = direction.normalized;
        float angle = Vector3.Angle(CameraTransform.forward,normalDirection);
        float distance=Vector3.Distance(objectToSee.position,CameraTransform.position);
        if (angle <= cameraFov && distance<maxDistance)
        {
            Debug.DrawRay(CameraTransform.position, direction, Color.green);
            return true;

        }
        Debug.DrawRay(CameraTransform.position, direction, Color.red);
        return false;
    }

    void AnalizarEnLentes(Renderer objetoRenderer)
    {
        if (analisys.enabled == false)
        {
            analisys.enabled=true;
        }
        Bounds b = objetoRenderer.bounds;
        Vector3 min = b.min;
        Vector3 max = b.max;

        esquinas[0] = new Vector3(min.x, min.y, min.z);
        esquinas[1] = new Vector3(max.x, min.y, min.z);
        esquinas[2] = new Vector3(min.x, max.y, min.z);
        esquinas[3] = new Vector3(max.x, max.y, min.z);
        esquinas[4] = new Vector3(min.x, min.y, max.z);
        esquinas[5] = new Vector3(max.x, min.y, max.z);
        esquinas[6] = new Vector3(min.x, max.y, max.z);
        esquinas[7] = new Vector3(max.x, max.y, max.z);

        float minX = 1f, maxX = 0f;
        float minY = 1f, maxY = 0f;
        bool algunPuntoDelante = false;

        for (int i = 0; i < 8; i++)
        {
            // Mono calcula el punto medio exacto entre ambos ojos del visor VR
            Vector3 vp = cameraVR.WorldToViewportPoint(esquinas[i], Camera.MonoOrStereoscopicEye.Mono);

            if (vp.z > 0f)
            {
                algunPuntoDelante = true;
                // Clamp01 recorta lo que sobresale del borde del lente para no inflar el porcentaje
                minX = Mathf.Min(minX, Mathf.Clamp01(vp.x));
                maxX = Mathf.Max(maxX, Mathf.Clamp01(vp.x));
                minY = Mathf.Min(minY, Mathf.Clamp01(vp.y));
                maxY = Mathf.Max(maxY, Mathf.Clamp01(vp.y));
            }
        }

        // Si está detrás de ti o no ocupa ancho/alto dentro del lente, no es visible
        if (!algunPuntoDelante || maxX <= minX || maxY <= minY)
        {
            Debug.Log("Fuera de los lentes (0% visible)");
            analisysTransform.localPosition = Vector2.zero;
            analisys.gameObject.SetActive(false);
            return;
        }

        
        float ancho = maxX - minX;
        float alto = maxY - minY;
        float porcentajeLente = (ancho * alto) * 100f;

        
        Vector2 centro = new Vector2((minX + maxX) / 2f, (minY + maxY) / 2f);

        analisysTransform.position = centro;

        analisys.gameObject.SetActive(true);

        
        float distanciaCanvas = Vector3.Distance(CameraTransform.position, canvasTransform.position);

        
        Vector3 esquinaInfIzqMundo = cameraVR.ViewportToWorldPoint(new Vector3(minX, minY, distanciaCanvas), Camera.MonoOrStereoscopicEye.Mono);
        Vector3 esquinaSupDerMundo = cameraVR.ViewportToWorldPoint(new Vector3(maxX, maxY, distanciaCanvas), Camera.MonoOrStereoscopicEye.Mono);

      
        Vector2 localMin = canvasTransform.InverseTransformPoint(esquinaInfIzqMundo);
        Vector2 localMax = canvasTransform.InverseTransformPoint(esquinaSupDerMundo);

       
        analisysTransform.localPosition = (localMin + localMax) / 2f;
        analisysTransform.sizeDelta = new Vector2(Mathf.Abs(localMax.x - localMin.x), Mathf.Abs(localMax.y - localMin.y));
        string zonaHorizontal = centro.x < 0.4f ? "Izquierda" : (centro.x > 0.6f ? "Derecha" : "Centro");
        string zonaVertical = centro.y < 0.4f ? "Abajo" : (centro.y > 0.6f ? "Arriba" : "Centro");



        Debug.Log($"Zona: {zonaVertical}-{zonaHorizontal} ({centro.x:F2}, {centro.y:F2}) | Ocupa: {porcentajeLente:F1}% de los lentes");
    }

    private void DetectObjectInRange()
    {
        bool isAnyObjectInSight=false;
        foreach(var objectTransform in _objectsToSee)
        {
            if (IsObjectOnFieldRange(objectTransform))
            {
                isAnyObjectInSight=true;
                objectRenderer=objectTransform.GetComponent<Renderer>();
                break;
            }
        }

        if (!isAnyObjectInSight)
        {
            analisys.enabled=false;
            return;
        }

        AnalizarEnLentes(objectRenderer);
    }
}
