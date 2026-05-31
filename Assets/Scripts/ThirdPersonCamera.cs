using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 0.05f;
    public float minYAngle = -20f;
    public float maxYAngle = 60f;
    public LayerMask collisionLayers;

    float yaw = 0f;
    float pitch = 30f;
    float currentDistance;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        currentDistance = distance;
        collisionLayers = ~LayerMask.GetMask("Player");
    }

    void LateUpdate()
    {
        if (Mouse.current == null || target == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue();
        yaw += mouseDelta.x * sensitivity;
        pitch -= mouseDelta.y * sensitivity;
        pitch = Mathf.Clamp(pitch, minYAngle, maxYAngle);

        Vector3 targetPos = target.position + Vector3.up * height;
        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 desiredDirection = rotation * Vector3.back;

        // raycast anti-glitch
        RaycastHit hit;
        if (Physics.SphereCast(targetPos, 0.3f, desiredDirection, out hit, distance, collisionLayers))
            currentDistance = Mathf.Clamp(hit.distance - 0.1f, 0.5f, distance);
        else
            currentDistance = Mathf.Lerp(currentDistance, distance, Time.deltaTime * 10f);

        transform.position = targetPos + desiredDirection * currentDistance;
        transform.LookAt(targetPos);
        target.rotation = Quaternion.Euler(0f, yaw, 0f);
    }
}