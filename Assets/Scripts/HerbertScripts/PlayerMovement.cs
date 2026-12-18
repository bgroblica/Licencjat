
using UnityEngine;
using UnityEngine.InputSystem;
using static GameStateManager;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float walkSpeed = 5f;
    [SerializeField] private float gravity = 30f;

    [Header("Looking")]
    [SerializeField] private float lookSensitivity = 0.2f;
    [SerializeField] private float lookAngleLimit = 90f;

    [Header("Knockback")]
    [SerializeField] private float knockbackDuration = 0.2f;
    [SerializeField] private float knockbackDamping = 8f;

    [Header("References")]
    [SerializeField] private Transform cameraPivot;
    [SerializeField] private CameraMovement cameraMovement;

    private CharacterController characterController;
    private InputAction moveInput;

    private float verticalVelocity;
    private Vector3 knockbackVelocity;

    private float lookAngle;
    private float knockbackTimer;

    private bool tutorialAllowsMovement;

    public bool CanMove { get; private set; }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        moveInput = InputSystem.actions.FindAction("Move");
    }

    public void SetTutorialMovement(bool allowed)
    {
        tutorialAllowsMovement = allowed;

        if (!allowed)
        {
            knockbackVelocity = Vector3.zero;
            knockbackTimer = 0f;
        }

        RefreshMovementPermission();
    }

    private void Start()
    {
        RefreshMovementPermission();
    }

    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged += GameStateChanged;
        }

        RefreshMovementPermission();
    }

    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= GameStateChanged;
        }
    }

    private void GameStateChanged(GameState state)
    {
        RefreshMovementPermission();
    }

    private void RefreshMovementPermission()
    {
        bool couldMove = CanMove;

        var manager = GameStateManager.Instance;

        CanMove = manager != null && (manager.CurrentState == GameState.Playing || (manager.CurrentState == GameState.Tutorial && tutorialAllowsMovement));

        if (CanMove && !couldMove)
        {
            SyncLookAngle();
        }

        if (!CanMove)
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Idle);
        }

        UpdateCursor();
    }

    private void UpdateCursor()
    {
        bool isCutscene = GameStateManager.Instance != null && GameStateManager.Instance.CurrentState == GameState.Cutscene;

        bool lockCursor = CanMove || isCutscene;

        Cursor.lockState = lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
        Cursor.visible = !lockCursor;
    }

    private void UpdateKnockback()
    {
        if (knockbackTimer > 0f)
        {
            knockbackTimer -= Time.deltaTime;

            knockbackVelocity *= Mathf.Exp(
                -knockbackDamping * Time.deltaTime);
        }
        else
        {
            knockbackVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        if (!CanMove) return;

        Movement(moveInput.ReadValue<Vector2>());

        UpdateCameraMovement();

        if (Mouse.current != null)
        {
            Looking(Mouse.current.delta.ReadValue());
        }
    }

    private void Movement(Vector2 moveVector)
    {
        moveVector = Vector2.ClampMagnitude(moveVector, 1f);

        Vector3 movement = (transform.forward * moveVector.y + transform.right * moveVector.x) * walkSpeed;

        if (characterController.isGrounded &&
            verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }
        else
        {
            verticalVelocity -= gravity * Time.deltaTime;
        }

        movement.y = verticalVelocity;

        UpdateKnockback();

        characterController.Move((movement + knockbackVelocity) * Time.deltaTime);
    }

    private void Looking(Vector2 mouseDelta)
    {
        lookAngle -= mouseDelta.y * lookSensitivity;

        lookAngle = Mathf.Clamp(lookAngle, -lookAngleLimit, lookAngleLimit);

        transform.rotation *= Quaternion.Euler(0f, mouseDelta.x * lookSensitivity, 0f);

        cameraPivot.localRotation = Quaternion.Euler(lookAngle, 0f, 0f);
    }

    private void UpdateCameraMovement()
    {
        Vector3 velocity = characterController.velocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;

        if (speed > 0.1f)
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Walking);
        }
        else
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Idle);
        }
    }

    public void ApplyKnockback(Vector3 direction, float force)
    {
        if (!CanMove)
            return;

        direction.y = 0f;
        direction.Normalize();

        knockbackVelocity = direction * force;
        knockbackTimer = knockbackDuration;
    }

    public void SyncLookAngle()
    {
        lookAngle = Mathf.DeltaAngle(0f, cameraPivot.localEulerAngles.x);

        lookAngle = Mathf.Clamp(lookAngle, -lookAngleLimit, lookAngleLimit);
    }
}
