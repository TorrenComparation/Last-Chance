using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [Tooltip("Player walking speed.")]
    [SerializeField] private float walkSpeed = 4f;

    [Tooltip("Player running speed while holding Shift.")]
    [SerializeField] private float runSpeed = 7f;

    [Header("Jump and Gravity")]
    [Tooltip("Maximum jump height in meters.")]
    [SerializeField] private float jumpHeight = 1.5f;

    [Tooltip("Gravity applied to the player. Use a negative value.")]
    [SerializeField] private float gravity = -20f;

    [SerializeField] private CharacterController controller;
    private float verticalVelocity;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
            return;

        // Read movement input from WASD or the arrow keys.
        float horizontalInput = 0f;
        float verticalInput = 0f;

        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            horizontalInput -= 1f;

        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            horizontalInput += 1f;

        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            verticalInput -= 1f;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            verticalInput += 1f;

        // Move relative to the player's facing direction.
        Vector3 moveDirection =
            transform.right * horizontalInput +
            transform.forward * verticalInput;

        // Prevent faster movement when moving diagonally.
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        // Run while either Shift key is held.
        bool isRunning =
            keyboard.leftShiftKey.isPressed ||
            keyboard.rightShiftKey.isPressed;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Keep the player grounded and check for a jump.
        if (controller.isGrounded)
        {
            if (verticalVelocity < 0f)
                verticalVelocity = -2f;

            // Jump when the Space key is pressed.
            if (keyboard.spaceKey.isPressed)
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Apply gravity over time.
        verticalVelocity += gravity * Time.deltaTime;

        Vector3 movement = moveDirection * currentSpeed;
        movement.y = verticalVelocity;

        controller.Move(movement * Time.deltaTime);
    }
}