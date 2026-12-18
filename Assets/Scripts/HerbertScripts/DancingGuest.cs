using DG.Tweening;
using UnityEngine;
using static GameStateManager;

public class DancingGuest : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float movementRadius = 1.5f;
    [SerializeField] private float moveDuration = 2f;
    [SerializeField] private float idleDuration = 0.5f;

    [Header("Rotation")]
    [SerializeField] private float rotationAmount = 30f;
    [SerializeField] private float rotationDuration = 1f;

    private Vector3 startPosition;

    private Tween movementTween;
    private Tween rotationTween;
    private Tween idleTween;
    private Tween scriptedMovementTween;

    public bool IsDancing { get; private set; }
    public bool IsMovingAside { get; private set; }

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void Start()
    {
        RefreshDancingPermission();
    }

    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }

        RefreshDancingPermission();
    }

    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }

        StopDancing();
        StopScriptedMovement();
    }

    private void HandleGameStateChanged(GameState state)
    {
        RefreshDancingPermission();
    }

    private void RefreshDancingPermission()
    {
        if (GameStateManager.Instance == null)
            return;

        GameState state = GameStateManager.Instance.CurrentState;

        switch (state)
        {
            case GameState.Playing:
                StopScriptedMovement();

                if (!IsDancing)
                {
                    IsDancing = true;
                    StartDancing();
                }
                break;

            case GameState.Paused:
                // Time.timeScale handles pausing.
                break;

            default:
                StopDancing();
                StopScriptedMovement();
                break;
        }
    }


    private void StartDancing()
    {
        if (!IsDancing)
            return;

        Vector2 randomDirection = Random.insideUnitCircle * movementRadius;

        Vector3 targetPosition = startPosition + new Vector3(randomDirection.x, 0f, randomDirection.y);

        movementTween = transform.DOMove(targetPosition, moveDuration).SetEase(Ease.InOutSine).OnComplete(() =>
            {
                if (!IsDancing)
                    return;

                idleTween = DOVirtual.DelayedCall(idleDuration, StartDancing, false).SetLink(gameObject);
            });

        rotationTween?.Kill();

        rotationTween = transform.DORotate(new Vector3(0f, rotationAmount, 0f), rotationDuration).SetRelative().SetLoops(2, LoopType.Yoyo);
    }

    public void StopDancing()
    {
        IsDancing = false;

        movementTween?.Kill();
        rotationTween?.Kill();
        idleTween?.Kill();

        movementTween = null;
        rotationTween = null;
        idleTween = null;
    }


    public Tween MoveAside(Vector3 destination, float speed)
    {
        if (!isActiveAndEnabled || speed <= 0f)
            return null;

        StopDancing();
        StopScriptedMovement();

        destination.y = transform.position.y;

        float distance = Vector3.Distance(transform.position, destination);

        if (distance <= 0.01f)
            return null;

        float duration = distance / speed;

        IsMovingAside = true;

        scriptedMovementTween = transform.DOMove(destination, duration).SetEase(Ease.InOutSine).SetLink(gameObject).OnComplete(() =>{IsMovingAside = false;}).OnKill(() =>{IsMovingAside = false;scriptedMovementTween = null;});

        return scriptedMovementTween;
    }

    public void StopScriptedMovement()
    {
        scriptedMovementTween?.Kill();
        scriptedMovementTween = null;

        IsMovingAside = false;
    }
}