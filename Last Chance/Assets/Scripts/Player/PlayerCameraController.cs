using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerCameraController : MonoBehaviour
{
    [Header("Camera References")]
    [Tooltip("Pivot positioned at the character's eye level.")]
    [SerializeField] private Transform cameraPivot;

    [Tooltip("The player's camera.")]
    [SerializeField] private Transform playerCamera;

    [Header("Mouse Settings")]
    [Tooltip("Mouse sensitivity.")]
    [SerializeField] private float sensitivity = 0.1f;

    [Tooltip("Lowest vertical camera angle.")]
    [SerializeField] private float minVerticalAngle = -65f;

    [Tooltip("Highest vertical camera angle.")]
    [SerializeField] private float maxVerticalAngle = 75f;

    [Header("Camera Position")]
    [Tooltip("Distance behind the player. Use 0 for first-person view.")]
    [SerializeField] private float cameraDistance = 0f;

    private float verticalRotation;

    private void Start()
    {
        if (cameraPivot == null || playerCamera == null)
        {
            Debug.LogError("Assign Camera Pivot and Player Camera in the Inspector.", this);
            enabled = false;
            return;
        }

        verticalRotation = cameraPivot.localEulerAngles.x;

        if (verticalRotation > 180f)
            verticalRotation -= 360f;

        // Position the camera at the pivot or behind the character.
        playerCamera.localPosition = new Vector3(0f, 0f, -cameraDistance);
        playerCamera.localRotation = Quaternion.identity;

        LockCursor();
    }

    private void Update()
    {
        Mouse mouse = Mouse.current;
        Keyboard keyboard = Keyboard.current;

        if (mouse == null)
            return;

        // Unlock the cursor by pressing Escape.
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            return;
        }

        // Lock the cursor again by clicking the left mouse button.
        if (Cursor.lockState != CursorLockMode.Locked)
        {
            if (mouse.leftButton.wasPressedThisFrame)
                LockCursor();

            return;
        }

        // Read mouse movement for the current frame.
        Vector2 mouseDelta = mouse.delta.ReadValue();

        // Rotate the player horizontally.
        float horizontalRotation = mouseDelta.x * sensitivity;
        transform.Rotate(Vector3.up * horizontalRotation);

        // Rotate the camera vertically and clamp its angle.
        verticalRotation -= mouseDelta.y * sensitivity;
        verticalRotation = Mathf.Clamp(
            verticalRotation,
            minVerticalAngle,
            maxVerticalAngle
        );

        cameraPivot.localRotation = Quaternion.Euler(verticalRotation, 0f, 0f);
    }

    private void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}