using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(KeyInventory))]
public class FirstPersonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform cameraTransform;
    [SerializeField] KeyInventory keyInventory;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float sprintSpeed = 9f;
    [SerializeField] float jumpHeight = 1.5f;
    [SerializeField] float gravity = -9.81f;

    [Header("Mouse Look")]
    [SerializeField] float mouseSensitivity = 2f;
    [SerializeField] float maxLookAngle = 80f;

    [Header("Input Actions")]
    [SerializeField] InputActionReference moveAction;      // Vector2
    [SerializeField] InputActionReference lookAction;      // Vector2
    [SerializeField] InputActionReference jumpAction;      // Button
    [SerializeField] InputActionReference sprintAction;    // Button
    [SerializeField] InputActionReference interactAction;  // Button (E, gamepad X, etc.)

    CharacterController characterController;
    Vector3 velocity;
    float cameraPitch = 0f;
    bool controlsEnabled = true;

    void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        if (keyInventory == null)
        {
            keyInventory = GetComponent<KeyInventory>();
        }

        SetInputEnabled(true);
    }

    void OnEnable()
    {
        if (moveAction != null) moveAction.action.Enable();
        if (lookAction != null) lookAction.action.Enable();
        if (jumpAction != null) jumpAction.action.Enable();
        if (sprintAction != null) sprintAction.action.Enable();
        if (interactAction != null) interactAction.action.Enable();
    }

    void OnDisable()
    {
        if (moveAction != null) moveAction.action.Disable();
        if (lookAction != null) lookAction.action.Disable();
        if (jumpAction != null) jumpAction.action.Disable();
        if (sprintAction != null) sprintAction.action.Disable();
        if (interactAction != null) interactAction.action.Disable();
    }

    void Update()
    {
        if (!controlsEnabled)
            return;
            
        HandleLook();
        HandleMovement();
        ApplyGravity();
    }

    void HandleLook()
    {
        if (lookAction == null || cameraTransform == null) return;

        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();

        float yaw = lookInput.x * mouseSensitivity;
        transform.Rotate(Vector3.up * yaw);

        cameraPitch -= lookInput.y * mouseSensitivity;
        cameraPitch = Mathf.Clamp(cameraPitch, -maxLookAngle, maxLookAngle);

        cameraTransform.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }

    void HandleMovement()
    {
        if (moveAction == null) return;

        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

        Vector3 moveDirection = transform.right * moveInput.x +
                                transform.forward * moveInput.y;

        bool isSprinting = sprintAction != null && sprintAction.action.IsPressed();
        float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;

        characterController.Move(moveDirection * currentSpeed * Time.deltaTime);

        HandleJump();
    }

    void HandleJump()
    {
        if (characterController.isGrounded)
        {
            if (velocity.y < 0f)
            {
                velocity.y = -2f;
            }

            if (jumpAction != null && jumpAction.action.triggered)
            {
                velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
    }

    void ApplyGravity()
    {
        velocity.y += gravity * Time.deltaTime;
        characterController.Move(velocity * Time.deltaTime);
    }

    // -- PUBLIC API -- //

    public void SetInputEnabled(bool enabled) 
    {
        controlsEnabled = enabled;

        {
            // Kill any motion
            velocity = Vector3.zero;
        }

        if (enabled)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}
