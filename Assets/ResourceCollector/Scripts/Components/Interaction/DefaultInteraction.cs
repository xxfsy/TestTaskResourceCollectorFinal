using System;

public class DefaultInteraction
{
    // пока что обрабатываем конкретную реализацию, но в будущем при надобности можно вынести в абастракцию IInteractable например и работать с ней,
    // но так как в данном тестовом нет вариативности с чем взаимодействовать кроме как со зданиями, то обрабатываем здание напрямую

    private BuildingView _currentTarget;

    public event Action<string, int> OnInteracted;
    public event Action OnInteracting;

    public void SetNewTarget(BuildingView newTarget)
    {
        _currentTarget = newTarget;
    }

    public void TryToInteract()
    {
        if (_currentTarget != null && _currentTarget.HandleTryingToGatherResources(out (string, int) gatheredResources))
        {
            OnInteracting?.Invoke();
            OnInteracted?.Invoke(gatheredResources.Item1, gatheredResources.Item2);
            _currentTarget = null;
        }
    }
}
