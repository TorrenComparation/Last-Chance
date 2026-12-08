
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Движение")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float sprintSpeed = 8f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -19.62f;

    [Header("Мышь")]
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float maxLookAngle = 85f;

    [Header("Анимации")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private float animationTransitionTime = 0.15f;

    private CharacterController controller;
    private Vector3 velocity;
    private float xRotation;

    private bool wasMoving;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        Move();
    }

    private void Move()
    {
        bool isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        float speed = Input.GetKey(KeyCode.LeftShift)
            ? sprintSpeed
            : walkSpeed;

        Vector3 move = (
            transform.right * x +
            transform.forward * z
        ).normalized;

        controller.Move(move * speed * Time.deltaTime);

        // Анимации
        bool isMoving = move.sqrMagnitude > 0.01f;

        if (isMoving != wasMoving)
        {
            wasMoving = isMoving;
            if (isMoving)
            {
                playerAnimator.SetBool("IsWalking", true);
                playerAnimator.CrossFade("Walk", animationTransitionTime);
            }
            else
            {
                playerAnimator.SetBool("IsWalking", false);
                playerAnimator.CrossFade("Idle", animationTransitionTime);
            }
           
        }

        // Прыжок
        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        // Гравитация
        velocity.y += gravity * Time.deltaTime;

        controller.Move(velocity * Time.deltaTime);
    }
}
