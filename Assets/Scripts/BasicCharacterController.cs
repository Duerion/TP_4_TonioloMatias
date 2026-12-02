using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class BasicCharacterController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Animator animator;
    [Tooltip("Cámara que define el 'norte'. Si se deja vacío usa Camera.main.")]
    [SerializeField] private Transform cameraTransform;

    [Header("Movement")]
    [SerializeField] private float walkSpeed = 3.5f;
    [SerializeField] private float runSpeed = 6.5f;
    [SerializeField] private float jumpHeight = 1.5f;
    [SerializeField] private float gravity = -20f;

    [Header("Rotation")]
    [Tooltip("Grados por segundo con los que el personaje se orienta hacia su dirección de movimiento.")]
    [SerializeField] private float rotationSpeed = 720f;

    private CharacterController characterController;
    private Vector3 verticalVelocity;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        if (animator == null)
            animator = GetComponentInChildren<Animator>();

        if (animator != null)
            animator.applyRootMotion = false;

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        if (animator != null)
            animator.SetBool("Grounded", characterController.isGrounded);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        HandleCursor();

        bool tauntRequested = TryStartTaunt();

        HandleMovement(tauntRequested);
    }

    private void HandleMovement(bool tauntRequested)
    {
        Vector2 input = Vector2.zero;

        if (Keyboard.current.wKey.isPressed)
            input.y += 1f;

        if (Keyboard.current.sKey.isPressed)
            input.y -= 1f;

        if (Keyboard.current.dKey.isPressed)
            input.x += 1f;

        if (Keyboard.current.aKey.isPressed)
            input.x -= 1f;

        input = Vector2.ClampMagnitude(input, 1f);

        bool isTaunting = tauntRequested || IsTaunting();
        bool isRunning = Keyboard.current.leftShiftKey.isPressed;

        if (isTaunting)
            input = Vector2.zero;

        float currentSpeed = isRunning ? runSpeed : walkSpeed;

        // Ejes de la cámara proyectados al plano horizontal.
        // Definen el "norte" del movimiento: W = hacia donde mira la cámara.
        Vector3 camForward = Vector3.forward;
        Vector3 camRight = Vector3.right;

        if (cameraTransform != null)
        {
            camForward = cameraTransform.forward;
            camRight = cameraTransform.right;
        }

        camForward.y = 0f;
        camRight.y = 0f;
        camForward.Normalize();
        camRight.Normalize();

        // Dirección deseada en el mundo, relativa a la cámara.
        Vector3 moveDirection = camForward * input.y + camRight * input.x;

        bool hasInput = input.sqrMagnitude > 0.01f;

        // El personaje solo rota cuando hay input de movimiento.
        // Si está quieto, girar la cámara no lo afecta.
        if (hasInput)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(moveDirection, Vector3.up);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime);
        }

        Vector3 movement = moveDirection * currentSpeed;

        // Blend Tree
        float speedValue = 0f;

        if (hasInput)
            speedValue = isRunning ? 1f : 0.5f;

        if (animator != null)
            animator.SetFloat("Speed", speedValue, 0.1f, Time.deltaTime);

        // Detección del suelo
        bool isGrounded = characterController.isGrounded;

        if (isGrounded && verticalVelocity.y < 0f)
            verticalVelocity.y = -2f;

        // Salto sin acumular pulsaciones
        if (isGrounded &&
            Keyboard.current.spaceKey.wasPressedThisFrame &&
            !isTaunting &&
            !IsJumping())
        {
            verticalVelocity.y =
                Mathf.Sqrt(jumpHeight * -2f * gravity);

            if (animator != null)
            {
                animator.ResetTrigger("Jump");
                animator.SetTrigger("Jump");
            }
        }

        // Gravedad
        verticalVelocity.y += gravity * Time.deltaTime;

        Vector3 velocity = movement + verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);

        // Actualizar Grounded después del movimiento
        if (animator != null)
            animator.SetBool("Grounded", characterController.isGrounded);
    }

    private bool IsJumping()
    {
        if (animator == null)
            return false;

        AnimatorStateInfo current =
            animator.GetCurrentAnimatorStateInfo(0);

        if (current.IsName("Jumping"))
            return true;

        if (animator.IsInTransition(0))
        {
            AnimatorStateInfo next =
                animator.GetNextAnimatorStateInfo(0);

            if (next.IsName("Jumping"))
                return true;
        }

        return false;
    }

    private bool TryStartTaunt()
    {
        if (Keyboard.current.gKey.wasPressedThisFrame &&
            characterController.isGrounded &&
            !IsTaunting() &&
            !IsJumping())
        {
            if (animator != null)
            {
                animator.SetTrigger("Taunt");
                return true;
            }
        }

        return false;
    }

    private bool IsTaunting()
    {
        if (animator == null)
            return false;

        AnimatorStateInfo current =
            animator.GetCurrentAnimatorStateInfo(0);

        if (current.IsName("Taunt"))
            return true;

        if (animator.IsInTransition(0))
        {
            AnimatorStateInfo next =
                animator.GetNextAnimatorStateInfo(0);

            if (next.IsName("Taunt"))
                return true;
        }

        return false;
    }

    private void HandleCursor()
    {
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}


