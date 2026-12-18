using System.Collections.Generic;
using UnityEngine.AI;

public class CutsceneContext
{
    public PlayerCutsceneController Player { get; }

    public NavMeshPath CalculatedPath { get; set; }

    public bool HasFailed { get; private set; }

    private readonly Dictionary<NavMeshAgent, float> controlledNPCs = new();

    private readonly HashSet<DancingGuest> controlledGuests = new();

    public CutsceneContext(PlayerCutsceneController player)
    {
        Player = player;
    }

    public void Fail()
    {
        HasFailed = true;
    }

    public void RegisterNPC(NavMeshAgent npc)
    {
        if (npc == null || controlledNPCs.ContainsKey(npc))
            return;

        controlledNPCs.Add(npc, npc.speed);
    }

    public void RestoreNPC(NavMeshAgent npc)
    {
        if (ReferenceEquals(npc, null))
            return;

        if (!controlledNPCs.TryGetValue(
            npc, out float originalSpeed))
        {
            return;
        }

        if (npc != null)
        {
            npc.speed = originalSpeed;

            if (npc.isActiveAndEnabled && npc.isOnNavMesh)
            {
                npc.isStopped = true;
                npc.ResetPath();
            }
        }

        controlledNPCs.Remove(npc);
    }


    public void RegisterGuest(DancingGuest guest)
    {
        if (guest != null)
            controlledGuests.Add(guest);
    }

    public void RestoreGuest(DancingGuest guest)
    {
        if (ReferenceEquals(guest, null))
            return;

        if (guest != null)
            guest.StopScriptedMovement();

        controlledGuests.Remove(guest);
    }


    public void Cleanup()
    {
        List<NavMeshAgent> npcs = new List<NavMeshAgent>(controlledNPCs.Keys);

        foreach (NavMeshAgent npc in npcs)
        {
            RestoreNPC(npc);
        }

        List<DancingGuest> guests = new List<DancingGuest>(controlledGuests);

        foreach (DancingGuest guest in guests)
        {
            RestoreGuest(guest);
        }
    }
}