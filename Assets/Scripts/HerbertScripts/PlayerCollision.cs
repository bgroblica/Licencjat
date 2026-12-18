using System;
using UnityEngine;
using static GameStateManager;

public class PlayerCollision : MonoBehaviour
{
    [Header("Stress")]
    [SerializeField] private float collisionStress = 0.015f;

    [Header("Knockback")]
    [SerializeField] private float knockbackForce = 30f;

    [Header("Collision")]
    [SerializeField] private float collisionCooldown = 0.6f;

    [Header("References")]
    [SerializeField] private StressBar stressBar;
    [SerializeField] private PlayerMovement playerMovement;
    [SerializeField] private DishHolder dishHolder;
    [SerializeField] private CameraEffects cameraEffects;
    [SerializeField] private Animator animator;

    private float lastCollisionTime = -Mathf.Infinity;

    private bool tutorialAllowed;

    private bool canCollide;

    public event Action OnPlayerCollided;


    private void OnEnable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged
                += GameStateChanged;
        }

        RefreshColPermission();
    }

    private void OnDisable()
    {
        if (GameStateManager.Instance != null)
        {
            GameStateManager.Instance.OnGameStateChanged
                -= GameStateChanged;
        }
    }

    private void GameStateChanged(GameState state)
    {
        RefreshColPermission();
    }
    public void SetTutorialCollision(bool allowed)
    {
        tutorialAllowed = allowed;

        RefreshColPermission();
    }

    private void Start()
    {
        RefreshColPermission();
    }
    private void RefreshColPermission()
    {
        var manager = GameStateManager.Instance;

        canCollide = manager != null && (manager.CurrentState == GameState.Playing || (manager.CurrentState == GameState.Tutorial && tutorialAllowed));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canCollide)
            return;

        if (!other.CompareTag("Obstacle"))
            return;

        if (Time.time < lastCollisionTime + collisionCooldown)
            return;

        if (playerMovement == null || !playerMovement.CanMove)
            return;

        lastCollisionTime = Time.time;

        ApplyCollisionEffects(other);
    }

    private void ApplyCollisionEffects(Collider other)
    {
        if (stressBar != null)
            stressBar.AddStress(collisionStress);

        Vector3 direction = transform.position - other.ClosestPoint(transform.position);

        direction.y = 0f;

        if (direction.sqrMagnitude < 0.001f)
        {
            direction = transform.position - other.bounds.center;
            direction.y = 0f;
        }

        if (direction.sqrMagnitude < 0.001f)
            direction = -transform.forward;

        direction.Normalize();

        playerMovement.ApplyKnockback(direction, knockbackForce);

        if (cameraEffects != null)
        {
            cameraEffects.ApplyKnockback(direction);
        }

        PlayCrashAnimation();

        Debug.Log("Player hit by: " + other.name);

        OnPlayerCollided?.Invoke();
    }

    private void PlayCrashAnimation()
    {
        if (animator == null)
            return;

        if (dishHolder != null && dishHolder.IsBusy)
            return;

        AnimatorStateInfo state = animator.GetCurrentAnimatorStateInfo(0);

        if (animator.IsInTransition(0))
            return;

        if (state.IsName("A_H_IdleNoFood") || state.IsName("A_H_IdleHoldingFood"))
        {
            animator.SetTrigger("Crashed");
        }
    }
}
