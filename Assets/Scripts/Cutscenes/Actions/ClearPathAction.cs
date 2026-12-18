using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

[Serializable]
public class ClearPathAction : CutsceneAction
{
    [Header("NPCs")]
    [SerializeField] private NavMeshAgent[] npcs;
    [SerializeField] private DancingGuest[] guests;

    [Header("Clearance Settings")]
    [SerializeField, Min(0.1f)]
    private float pathClearance = 1.8f;

    [SerializeField, Min(0.1f)]
    private float searchRadius = 4f;

    [SerializeField, Min(0.1f)]
    private float moveSpeed = 3f;

    [SerializeField, Min(0.1f)]
    private float guestMoveSpeed = 1.5f;

    [SerializeField, Min(0.1f)]
    private float timeout = 5f;

    public override IEnumerator Execute(
        CutsceneContext context)
    {
        if (context.CalculatedPath == null)
        {
            Debug.LogError("No path to clear!");
            context.Fail();
            yield break;
        }

        Vector3[] corners =
            context.CalculatedPath.corners;

        List<NavMeshAgent> movingNPCs = new();
        List<DancingGuest> movingGuests = new();

        MoveNPCs(context, corners, movingNPCs);
        MoveGuests(context, corners, movingGuests);

        yield return WaitForClearance(context, corners, movingNPCs, movingGuests);
    }

    // NAVIGATION NPCs

    private void MoveNPCs(CutsceneContext context, Vector3[] corners, List<NavMeshAgent> movingNPCs)
    {
        if (npcs == null)
            return;

        foreach (NavMeshAgent npc in npcs)
        {
            if (npc == null || !npc.isActiveAndEnabled || !npc.isOnNavMesh)
            {
                continue;
            }

            if (DistanceToPath(npc.transform.position, corners) >= pathClearance)
            {
                continue;
            }

            NavMeshQueryFilter filter = new()
            {
                agentTypeID = npc.agentTypeID,
                areaMask = npc.areaMask
            };

            if (!TryFindClearPosition(npc.transform.position, corners, filter, npc, out Vector3 destination))
            {
                Debug.LogWarning($"No clear position found for {npc.name}");

                continue;
            }

            context.RegisterNPC(npc);

            npc.speed = moveSpeed;
            npc.isStopped = false;

            if (npc.SetDestination(destination))
            {
                movingNPCs.Add(npc);

                Debug.DrawLine(npc.transform.position, destination, Color.yellow, 10f);
            }
            else
            {
                context.RestoreNPC(npc);
            }
        }
    }

    // DANCING GUESTS

    private void MoveGuests(CutsceneContext context, Vector3[] corners, List<DancingGuest> movingGuests)
    {
        if (guests == null)
            return;

        foreach (DancingGuest guest in guests)
        {
            if (guest == null || !guest.isActiveAndEnabled)
                continue;

            guest.StopDancing();

            if (DistanceToPath(guest.transform.position, corners) >= pathClearance)
            {
                continue;
            }

            NavMeshQueryFilter filter = new()
            {
                agentTypeID = NavMesh.GetSettingsByIndex(0).agentTypeID,

                areaMask = NavMesh.AllAreas
            };

            if (!TryFindClearPosition(guest.transform.position, corners, filter, null, out Vector3 destination))
            {
                Debug.LogWarning($"No clear position found for {guest.name}");

                continue;
            }

            context.RegisterGuest(guest);

            guest.MoveAside(destination, guestMoveSpeed);

            if (guest.IsMovingAside)
            {
                movingGuests.Add(guest);

                Debug.DrawLine(guest.transform.position, destination, Color.cyan, 10f);
            }
            else
            {
                context.RestoreGuest(guest);
            }
        }
    }


    private IEnumerator WaitForClearance(CutsceneContext context, Vector3[] corners, List<NavMeshAgent> movingNPCs, List<DancingGuest> movingGuests)
    {
        float elapsedTime = 0f;

        while ((movingNPCs.Count > 0 || movingGuests.Count > 0) && elapsedTime < timeout)
        {
            for (int i = movingNPCs.Count - 1; i >= 0; i--)
            {
                NavMeshAgent npc = movingNPCs[i];

                if (npc == null || !npc.isActiveAndEnabled || !npc.isOnNavMesh)
                {
                    context.RestoreNPC(npc);
                    movingNPCs.RemoveAt(i);
                    continue;
                }

                bool isClear = DistanceToPath(
                    npc.transform.position, corners)
                    >= pathClearance;

                if (isClear)
                {
                    context.RestoreNPC(npc);
                    movingNPCs.RemoveAt(i);
                }
            }

            for (int i = movingGuests.Count - 1; i >= 0; i--)
            {
                DancingGuest guest = movingGuests[i];

                if (guest == null || !guest.isActiveAndEnabled || !guest.IsMovingAside)
                {
                    context.RestoreGuest(guest);
                    movingGuests.RemoveAt(i);
                }
            }

            elapsedTime += Time.deltaTime;

            yield return null;
        }

        if (movingNPCs.Count > 0 || movingGuests.Count > 0)
        {
            Debug.LogWarning("Some NPCs could not clear the path in time.");
        }

        foreach (NavMeshAgent npc in movingNPCs)
        {
            context.RestoreNPC(npc);
        }

        foreach (DancingGuest guest in movingGuests)
        {
            context.RestoreGuest(guest);
        }
    }


    private bool TryFindClearPosition(Vector3 origin, Vector3[] corners, NavMeshQueryFilter filter, NavMeshAgent npc, out Vector3 destination)
    {
        destination = Vector3.zero;

        float bestDistance = float.PositiveInfinity;
        bool foundPosition = false;

        NavMeshHit startHit = default;

        if (npc == null)
        {
            if (!NavMesh.SamplePosition(origin, out startHit, 0.5f, filter))
            {
                return false;
            }
        }

        for (int ring = 1; ring <= 4; ring++)
        {
            float radius = searchRadius * ring / 4f;

            for (int i = 0; i < 12; i++)
            {
                float angle = i * 30f * Mathf.Deg2Rad;

                Vector3 direction = new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

                Vector3 candidate = origin + direction * radius;

                if (!NavMesh.SamplePosition( candidate,out NavMeshHit hit,0.5f,filter))
                {
                    continue;
                }

                if (DistanceToPath(hit.position, corners)
                    < pathClearance + 0.3f)
                {
                    continue;
                }

                if (npc != null)
                {

                    NavMeshPath testPath = new();

                    if (!npc.CalculatePath(
                        hit.position, testPath))
                    {
                        continue;
                    }

                    if (testPath.status !=
                        NavMeshPathStatus.PathComplete)
                    {
                        continue;
                    }
                }
                else
                {
                    if (NavMesh.Raycast(startHit.position, hit.position, out _, filter))
                    {
                        continue;
                    }
                }

                float distance = Vector3.Distance(
                    origin, hit.position);

                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    destination = hit.position;
                    foundPosition = true;
                }
            }

            if (foundPosition)
                break;
        }

        return foundPosition;
    }


    private float DistanceToPath(Vector3 position, Vector3[] corners)
    {
        float closestDistance = float.PositiveInfinity;

        position.y = 0f;

        for (int i = 0; i < corners.Length - 1; i++)
        {
            Vector3 start = corners[i];
            Vector3 end = corners[i + 1];

            start.y = 0f;
            end.y = 0f;

            Vector3 segment = end - start;

            float lengthSquared = segment.sqrMagnitude;

            if (lengthSquared < 0.0001f)
                continue;

            float t = Mathf.Clamp01(Vector3.Dot(position - start, segment) / lengthSquared);

            Vector3 closestPoint = start + segment * t;

            float distance = Vector3.Distance(position, closestPoint);

            closestDistance = Mathf.Min(closestDistance, distance);
        }

        return closestDistance;
    }
}