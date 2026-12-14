using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 4f;
    public float sensitivity = 0.15f;

    private CharacterController controller;
    private Transform playerCamera;
    private float cameraRotation = 0f;
    private float verticalVelocity = 0f;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        playerCamera = GetComponentInChildren<Camera>().transform;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (Keyboard.current == null || Mouse.current == null)
            return;

        float x = 0f;
        float z = 0f;

        if (Keyboard.current.wKey.isPressed) z += 1;
        if (Keyboard.current.sKey.isPressed) z -= 1;
        if (Keyboard.current.aKey.isPressed) x -= 1;
        if (Keyboard.current.dKey.isPressed) x += 1;

        Vector3 move = transform.right * x + transform.forward * z;

        if (controller.isGrounded && verticalVelocity < 0)
            verticalVelocity = -2f;

        verticalVelocity += -9.81f * Time.deltaTime;

        controller.Move(
            (move.normalized * speed +
            Vector3.up * verticalVelocity) * Time.deltaTime
        );

        Vector2 mouse = Mouse.current.delta.ReadValue();

        transform.Rotate(Vector3.up * mouse.x * sensitivity);

        cameraRotation -= mouse.y * sensitivity;
        cameraRotation = Mathf.Clamp(cameraRotation, -85f, 85f);

        playerCamera.localRotation =
            Quaternion.Euler(cameraRotation, 0f, 0f);

        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
