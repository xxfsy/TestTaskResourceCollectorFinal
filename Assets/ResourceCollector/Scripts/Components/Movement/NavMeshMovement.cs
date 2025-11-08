using System;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshMovement : ITickable
{
    public event Action OnMovementStarted;
    public event Action OnMovementFinished;

    private NavMeshAgent _agent;

    private bool _isMoving;

    public float TickCooldown { get; private set; }

    public NavMeshMovement(NavMeshAgent navMeshAgent)
    {
        _agent = navMeshAgent;
    }

    public void Move(Vector3 position)
    {
        _isMoving = true;

        _agent.SetDestination(position);

        OnMovementStarted?.Invoke();
    }

    public void SetTickCooldown(float cooldown)
    {
        TickCooldown = cooldown;
    }

    public void Tick()
    {
        if (_agent.pathPending)
            return;

        bool reachedDestination = (!_agent.hasPath || _agent.remainingDistance <= _agent.stoppingDistance) && _agent.velocity.sqrMagnitude < 0.01f;

        if (reachedDestination && _isMoving)
        {
            _isMoving = false;
            OnMovementFinished?.Invoke();
        }
    }
}
