using UnityEngine;

public class CameraMovement : MonoBehaviour
{
    public enum CameraMovementState
    {
        Idle,
        Walking,
        Running
    }

    [Header("Idle")]
    [SerializeField] private float idleAmplitude = 0.008f;
    [SerializeField] private float idleFrequency = 0.3f;

    [Header("Walking")]
    [SerializeField] private float walkAmplitude = 0.035f;
    [SerializeField] private float walkFrequency = 1.8f;

    [Header("Running")]
    [SerializeField] private float runAmplitude = 0.065f;
    [SerializeField] private float runFrequency = 2.8f;

    [Header("Transitions")]
    [SerializeField] private float transitionSpeed = 5f;

    private CameraMovementState currentState = CameraMovementState.Idle;

    private float currentAmplitude;
    private float currentFrequency;
    private float targetAmplitude;
    private float targetFrequency;

    private float movementPhase;
    private Vector3 originalPosition;

    private void Awake()
    {
        originalPosition = transform.localPosition;
    }

    private void Start()
    {
        SetMovement(CameraMovementState.Idle);
    }

    private void LateUpdate()
    {
        currentAmplitude = Mathf.Lerp(currentAmplitude, targetAmplitude, transitionSpeed * Time.deltaTime);
        currentFrequency = Mathf.Lerp(currentFrequency, targetFrequency, transitionSpeed * Time.deltaTime);

        movementPhase += currentFrequency * Mathf.PI * 2f * Time.deltaTime;

        float verticalOffset = Mathf.Sin(movementPhase) * currentAmplitude;
        float horizontalOffset = Mathf.Cos(movementPhase * 0.5f) * currentAmplitude * 0.5f;

        Vector3 movementOffset = new Vector3(horizontalOffset, verticalOffset, 0f);

        transform.localPosition = originalPosition + movementOffset;
    }

    public void SetMovement(CameraMovementState state)
    {
        currentState = state;

        switch (currentState)
        {
            case CameraMovementState.Idle:
                targetAmplitude = idleAmplitude;
                targetFrequency = idleFrequency;
                break;

            case CameraMovementState.Walking:
                targetAmplitude = walkAmplitude;
                targetFrequency = walkFrequency;
                break;

            case CameraMovementState.Running:
                targetAmplitude = runAmplitude;
                targetFrequency = runFrequency;
                break;
        }
    }
}
