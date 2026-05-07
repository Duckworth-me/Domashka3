using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 6f; // Ќазва зм≥нена з moveSpeed на speed дл€ роботи бустер≥в
    public float gravity = -20f;
    public float mouseSensitivity = 2f;
    public bool isFlying = false; // «м≥нна дл€ бустера польоту

    public Transform cameraTransform;

    private CharacterController controller;
    private float yVelocity;
    private float cameraPitch;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        Look();
        Move();
    }

    void Look()
    {
        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * mouseSensitivity;

        transform.Rotate(Vector3.up * mouseDelta.x);

        cameraPitch -= mouseDelta.y;
        cameraPitch = Mathf.Clamp(cameraPitch, -75f, 75f);
        cameraTransform.localEulerAngles = new Vector3(cameraPitch, 0f, 0f);
    }

    void Move()
    {
        Vector3 input = Vector3.zero;

        if (Keyboard.current.wKey.isPressed) input += Vector3.forward;
        if (Keyboard.current.sKey.isPressed) input += Vector3.back;
        if (Keyboard.current.aKey.isPressed) input += Vector3.left;
        if (Keyboard.current.dKey.isPressed) input += Vector3.right;

        input = input.normalized;

        // –озрахунок руху (використовуЇмо TransformDirection, щоб ходити туди, куди дивимось)
        Vector3 move = transform.TransformDirection(input) * speed;

        // Ћог≥ка грав≥тац≥њ
        if (isFlying)
        {
            // якщо летимо Ч обнул€Їмо вертикальну швидк≥сть
            yVelocity = 0;
        }
        else
        {
            // якщо на земл≥ Ч п≥дтримуЇмо невеликий тиск вниз
            if (controller.isGrounded && yVelocity < 0f)
            {
                yVelocity = -2f;
            }

            // «вичайна грав≥тац≥€
            yVelocity += gravity * Time.deltaTime;
        }

        move.y = yVelocity;

        controller.Move(move * Time.deltaTime);
    }
}