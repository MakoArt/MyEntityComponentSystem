using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float speed = 6f;          // Velocidad de movimiento
    public float mouseSensitivity = 150f; // Sensibilidad del ratón

    private float rotationX = 0f;     // Rotación vertical de la cámara
    public Transform playerCamera;    // Arrastra aquí tu cámara

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked; // Bloquea el cursor al centro
    }

    void Update()
    {
        // ---------------------------
        // MOVIMIENTO WASD SIN GRAVEDAD
        // ---------------------------
        float h = Input.GetAxis("Horizontal"); // A / D
        float v = Input.GetAxis("Vertical");   // W / S

        Vector3 move = transform.right * h + transform.forward * v;
        transform.position += move * speed * Time.deltaTime;

        // ---------------------------
        // ROTACIÓN DEL PLAYER (Y)
        // ---------------------------
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity * Time.deltaTime;
        transform.Rotate(Vector3.up * mouseX);

        // ---------------------------
        // ROTACIÓN DE LA CÁMARA (X)
        // ---------------------------
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity * Time.deltaTime;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -80f, 80f); // Limita la rotación vertical

        playerCamera.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
    }
}
