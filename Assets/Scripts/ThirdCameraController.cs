
using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    [Header("Target")]
    public Transform target;

    [Header("Camera Settings")]
    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 0.15f;

    [Header("Vertical Limits")]
    public float minPitch = -30f;
    public float maxPitch = 70f;

    private float yaw;
    private float pitch = 15f;

    private void Start()
    {
        if (target == null)
        {
            Debug.LogError("ThirdPersonCamera: No se asignó el Target.");
            enabled = false;
            return;
        }

        yaw = target.eulerAngles.y;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        // El mouse solamente modifica la orientación de la cámara.
        if (Mouse.current != null &&
            Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 mouse = Mouse.current.delta.ReadValue();

            yaw += mouse.x * sensitivity;
            pitch -= mouse.y * sensitivity;

            pitch = Mathf.Clamp(pitch, minPitch, maxPitch);
        }

        Quaternion cameraRotation = Quaternion.Euler(pitch, yaw, 0f);

        // Punto de seguimiento: posición actual del personaje.
        Vector3 focusPosition =
            target.position + Vector3.up * height;

        // Posición orbital alrededor del personaje.
        Vector3 cameraPosition =
            focusPosition -
            cameraRotation * Vector3.forward * distance;

        // Actualización directa: sin retrasos ni desplazamientos independientes.
        transform.position = cameraPosition;
        transform.LookAt(focusPosition);
    }
}


