using UnityEngine;

public class StrategyCameraController : MonoBehaviour
{
    [Header("Zoom Settings")]
    public float zoomSpeed = 10f;
    public float minDistance = 5f;
    public float maxDistance = 50f;

    [Header("Rotation Settings")]
    public float rotationSpeed = 3f;
    public float minPitch = 10f;
    public float maxPitch = 80f;

    [Header("Pan Settings")]
    public float panSpeed = 0.5f;

    [Header("Pivot Settings")]
    public float pivotForward = 10f;

    [Header("Pivot Marker")]
    public GameObject pivotMarkerPrefab;
    private GameObject pivotMarkerInstance;

    private Vector3 pivot;
    private float yaw;
    private float pitch;
    private float distance;

    // For smooth panning
    private Vector3 panStartPivot;
    private Vector3 panStartMousePos;
    private bool isPanning = false;



    void Start()
    {
        pivot = transform.position + transform.forward * pivotForward;
        Vector3 offset = transform.position - pivot;
        distance = offset.magnitude;

        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x;

        if (pivotMarkerPrefab != null)
        {
            pivotMarkerInstance = Instantiate(pivotMarkerPrefab, pivot, Quaternion.identity);
            pivotMarkerInstance.transform.localScale = Vector3.one * 0.5f;
        }
    }

    void Update()
    {
        HandleZoom();
        HandleRotation();
        HandlePan();

        // Update camera position/rotation
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);
        Vector3 offset = rotation * new Vector3(0, 0, -distance);
        transform.position = pivot + offset;
        transform.rotation = rotation;

        // Update pivot marker
        if (pivotMarkerInstance != null)
            pivotMarkerInstance.transform.position = pivot;
    }

    void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (Mathf.Abs(scroll) > 0.01f)
        {
            distance -= scroll * zoomSpeed;
            distance = Mathf.Clamp(distance, minDistance, maxDistance);
        }
    }

    void HandleRotation()
    {
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * rotationSpeed;
            pitch -= Input.GetAxis("Mouse Y") * rotationSpeed;
            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }
    }

    void HandlePan()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // Record starting pivot and mouse position
            panStartPivot = pivot;
            panStartMousePos = Input.mousePosition;
            isPanning = true;
        }

        if (Input.GetMouseButtonUp(0))
        {
            isPanning = false;
        }

        if (isPanning)
        {
            Vector3 mouseDelta = Input.mousePosition - panStartMousePos;

            // Convert delta to world movement along camera's X/Z plane
            Vector3 right = transform.right;
            Vector3 forward = Vector3.Cross(Vector3.up, right).normalized;

            float moveX = -mouseDelta.x * panSpeed * 0.01f * distance; // scaled
            float moveZ = mouseDelta.y * panSpeed * 0.01f * distance;

            pivot = panStartPivot + right * moveX + forward * moveZ;
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawSphere(pivot, 0.5f);
    }
}
