using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using DG.Tweening;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(NavMeshAgent))]
public class PlayerCutsceneController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform cameraPivot;

    [Header("Camera Settings")]
    [SerializeField] private float lookAngleLimit = 90f;
    [SerializeField] private Ease rotationEase = Ease.InOutSine;

    [Header("Camera Movement")]
    [SerializeField] private CameraMovement cameraMovement;
    [SerializeField] private float runningSpeedThreshold = 6f;

    [Header("Navigation Settings")]
    [SerializeField, Min(0.1f)] private float navMeshSampleDistance = 2f;
    [SerializeField, Min(0.1f)] private float stuckTimeout = 2f;

    private CharacterController characterController;

    private Tween bodyRotationTween;
    private Tween cameraRotationTween;

    private NavMeshAgent agent;
    private bool isUsingAgent;

    private bool stopMovement;

    public bool IsMoving { get; private set; }
    public bool ReachedDestination { get; private set; }

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();
        agent = GetComponent<NavMeshAgent>();

        agent.enabled = false;
    }


    private void UpdateCameraMovement()
    {
        float speed = agent.velocity.magnitude;

        if (speed <= 0.1f)
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Idle);
        }
        else if (speed < runningSpeedThreshold)
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Walking);
        }
        else
        {
            cameraMovement.SetMovement(CameraMovement.CameraMovementState.Running);
        }
    }
    public IEnumerator RotateTo(float yaw, float pitch, float duration)
    {
        StopRotation();

        pitch = Mathf.Clamp(pitch, -lookAngleLimit, lookAngleLimit);

        Tween bodyTween = transform.DORotateQuaternion(Quaternion.Euler(0f, yaw, 0f), duration).SetEase(rotationEase);
        Tween cameraTween = cameraPivot.DOLocalRotateQuaternion(Quaternion.Euler(pitch, 0f, 0f), duration).SetEase(rotationEase);

        bodyRotationTween = bodyTween;
        cameraRotationTween = cameraTween;

        while (bodyTween.IsActive() && !bodyTween.IsComplete() || cameraTween.IsActive() && !cameraTween.IsComplete())
        {
            yield return null;
        }

        if (bodyRotationTween == bodyTween)
        {
            bodyRotationTween = null;
        }

        if (cameraRotationTween == cameraTween)
        {
            cameraRotationTween = null;
        }
    }

    public IEnumerator LookAround(
        float yawOffset, float targetPitch, float duration)
    {
        float currentYaw = transform.eulerAngles.y;

        yield return RotateTo(currentYaw + yawOffset, targetPitch, duration);
    }

    public IEnumerator LookAt(Vector3 target, float duration)
    {
        Vector3 direction = target - cameraPivot.position;

        if (direction.sqrMagnitude < 0.0001f)
            yield break;

        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        float horizontalDistance = new Vector2(direction.x, direction.z).magnitude;

        float pitch = -Mathf.Atan2(direction.y, horizontalDistance) * Mathf.Rad2Deg;

        if (horizontalDistance < 0.0001f)
            yaw = transform.eulerAngles.y;

        yield return RotateTo(yaw, pitch, duration);
    }

    public IEnumerator FaceDirection(Vector3 direction, float duration)
    {
        direction.y = 0f;

        if (direction.sqrMagnitude < 0.0001f)
            yield break;

        float yaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;

        yield return RotateTo(yaw, 0f, duration);
    }


    public bool TryCalculatePath(Vector3 destination, out NavMeshPath path)
    {
        path = new NavMeshPath();

        NavMeshQueryFilter filter = new NavMeshQueryFilter
        {
            agentTypeID = agent.agentTypeID,
            areaMask = agent.areaMask
        };

        if (!NavMesh.SamplePosition(transform.position, out NavMeshHit startHit, navMeshSampleDistance, filter))
        {
            Debug.LogWarning("Player is not near the NavMesh!");
            return false;
        }

        if (!NavMesh.SamplePosition(destination, out NavMeshHit destinationHit, navMeshSampleDistance, filter))
        {
            Debug.LogWarning("Destination is not near the NavMesh!");
            return false;
        }

        return NavMesh.CalculatePath(startHit.position, destinationHit.position, filter, path) && path.status == NavMeshPathStatus.PathComplete;
    }

    private bool EnableNavigation(float speed)
    {
        characterController.enabled = false;

        agent.enabled = true;
        isUsingAgent = true;

        if (!agent.isOnNavMesh)
        {
            Debug.LogError("Player agent is not on the NavMesh!");

            DisableNavigation();
            return false;
        }

        agent.speed = speed;
        agent.updatePosition = true;
        agent.updateRotation = true;
        agent.isStopped = false;

        return true;
    }

    private void DisableNavigation()
    {
        if (!isUsingAgent) return;

        if (agent.enabled)
        {
            if (agent.isOnNavMesh)
            {
                agent.isStopped = true;
                agent.ResetPath();
            }

            agent.enabled = false;
        }

        characterController.enabled = true;
        isUsingAgent = false;

        cameraMovement.SetMovement(CameraMovement.CameraMovementState.Idle);
    }


    public IEnumerator FollowPath(NavMeshPath path, float speed)
    {
        if (IsMoving)
            yield break;

        ReachedDestination = false;

        if (path == null || path.status != NavMeshPathStatus.PathComplete || path.corners.Length == 0 || speed <= 0f)
        {
            yield break;
        }

        StopRotation();

        if (!EnableNavigation(speed))
            yield break;

        if (!agent.SetPath(path))
        {
            Debug.LogError("Agent could not follow the path!");

            DisableNavigation();
            yield break;
        }

        stopMovement = false;
        IsMoving = true;

        float stuckTimer = 0f;
        float bestDistance = float.PositiveInfinity;

        while (!stopMovement)
        {
            if (!agent.isOnNavMesh)
                break;

            while (!stopMovement)
            {
                if (!agent.isOnNavMesh) break;

                UpdateCameraMovement();

                if (agent.pathPending)
                {
                    yield return null;
                    continue;
                }

                if (agent.pathStatus != NavMeshPathStatus.PathComplete)
                {
                    Debug.LogWarning("Navigation path is no longer valid!");
                    break;
                }

                float remainingDistance = agent.remainingDistance;

                if (remainingDistance <= agent.stoppingDistance)
                {
                    ReachedDestination = true;
                    break;
                }

                if (remainingDistance < bestDistance - 0.01f)
                {
                    bestDistance = remainingDistance;
                    stuckTimer = 0f;
                }
                else
                {
                    stuckTimer += Time.deltaTime;
                }

                if (stuckTimer >= stuckTimeout)
                {
                    Debug.LogWarning("Player navigation is blocked!");
                    break;
                }

                yield return null;
            }

            DisableNavigation();

            IsMoving = false;
        }
    }


    public void StopRotation()
    {
        bodyRotationTween?.Kill();
        cameraRotationTween?.Kill();

        bodyRotationTween = null;
        cameraRotationTween = null;
    }

    public void StopMovement()
    {
        stopMovement = true;

        DisableNavigation();

        IsMoving = false;
    }

    public void StopAllActions()
    {
        StopRotation();
        StopMovement();
    }

    private void OnDisable()
    {
        StopAllActions();
    }
}