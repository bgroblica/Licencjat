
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

    private bool hasStartedDancing;

    private void Awake()
    {
        startPosition = transform.position;
    }

    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged += HandleGameStateChanged;
        }
    }
    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged -= HandleGameStateChanged;
        }
    }

    private void HandleGameStateChanged(GameState state)
    {
        if (state == GameState.Playing && !hasStartedDancing)
        {
            hasStartedDancing = true;
            StartDancing();
        }
    }
    private void StartDancing()
    {
        Vector2 randomDirection = Random.insideUnitCircle * movementRadius;

        Vector3 targetPosition = startPosition + new Vector3(randomDirection.x, 0f, randomDirection.y);

        movementTween = movementTween = transform.DOMove(targetPosition, moveDuration).SetEase(Ease.InOutSine).OnComplete(() => {idleTween = DOVirtual.DelayedCall(idleDuration, StartDancing, false).SetLink(gameObject);});

        rotationTween = transform.DORotate(new Vector3(0f, rotationAmount, 0f), rotationDuration).SetRelative().SetLoops(2, LoopType.Yoyo);
    }

    private void OnDestroy()
    {
        movementTween?.Kill();
        rotationTween?.Kill();
        idleTween?.Kill();
    }
}
