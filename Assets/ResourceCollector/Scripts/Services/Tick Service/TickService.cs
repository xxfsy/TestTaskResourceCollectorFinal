using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TickService : MonoBehaviour
{
    private Dictionary<ITickable, float> _tickablesCooldownTimers = new();

    private float _timeFromLastTick;

    private const float _timerToCooldownTickDefaultValue = 0f;

    private void Update()
    {
        float now = Time.time;

        _timeFromLastTick = now - _timeFromLastTick;

        TickAll(_timeFromLastTick);

        _timeFromLastTick = now;
    }

    public void Register(ITickable tickable)
    {
        if (!_tickablesCooldownTimers.ContainsKey(tickable))
            _tickablesCooldownTimers.Add(tickable, _timerToCooldownTickDefaultValue);
    }

    public void Unregister(ITickable tickable)
    {
        _tickablesCooldownTimers.Remove(tickable);
    }

    private void TickAll(float timeFromLastTick)
    {
        List<ITickable> tickables = _tickablesCooldownTimers.Keys.ToList<ITickable>();

        foreach (ITickable tickable in tickables)
        {
            if (tickable == null)
                continue;

            float timerToCooldownTick = _tickablesCooldownTimers[tickable];

            timerToCooldownTick += timeFromLastTick;

            if (timerToCooldownTick >= tickable.TickCooldown)
            {
                timerToCooldownTick = 0;
                tickable.Tick();
            }

            _tickablesCooldownTimers[tickable] = timerToCooldownTick;
        }
    }
}
