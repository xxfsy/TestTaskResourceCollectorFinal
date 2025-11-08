using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerComposite : MonoBehaviour
{
    // зависим от конкретных реализаций, так как в тестовом нет вариативности, но в будущем можно вынести для каждого компонента абстракцию и зависить от нее, тем самым поддерживая вариативность компонентов.
    private DefaultAnimator _animator;
    private DefaultInput _input;
    private DefaultInteraction _interaction;
    private NavMeshMovement _movement;
    private CollectedResourcesModel _resourcesModel;

    private List<IDisposable> _disposables = new List<IDisposable>();

    private bool _isInitialized;

    public void Initialize(DefaultAnimator animatorComponent, DefaultInput inputComponent, DefaultInteraction interactionComponent, NavMeshMovement movementComponent, CollectedResourcesModel resourcesModel)
    {
        _animator = animatorComponent;
        _input = inputComponent;
        _interaction = interactionComponent;
        _movement = movementComponent;
        _resourcesModel = resourcesModel;

        _disposables.Add(_input);

        Subscribe();

        _isInitialized = true;

        Debug.Log("Player has been initialized");
    }

    private void OnEnable()
    {
        if (_isInitialized)
            Subscribe();
    }

    private void OnDisable()
    {
        if (_isInitialized)
            Unsubscribe();
    }

    private void OnDestroy()
    {
        foreach (IDisposable disposable in _disposables)
        {
            disposable.Dispose();

            Debug.Log(disposable + " has been disposed");
        }

        Debug.Log(name + " and his components has been disposed");
    }

    private void Subscribe()
    {
        _input.OnMovePressed += _movement.Move;
        _input.OnInteractPressed += _interaction.SetNewTarget;

        _movement.OnMovementStarted += _animator.PlayWalkAnim;
        _movement.OnMovementFinished += _animator.PlayIdleAnim;
        _movement.OnMovementFinished += _interaction.TryToInteract;

        _interaction.OnInteracting += _animator.PlayGatherAnim;
        _interaction.OnInteracted += _resourcesModel.AddResource;
    }

    private void Unsubscribe()
    {
        _input.OnMovePressed -= _movement.Move;
        _input.OnInteractPressed -= _interaction.SetNewTarget;

        _movement.OnMovementStarted -= _animator.PlayWalkAnim;
        _movement.OnMovementFinished -= _animator.PlayIdleAnim;
        _movement.OnMovementFinished -= _interaction.TryToInteract;

        _interaction.OnInteracting -= _animator.PlayGatherAnim;
        _interaction.OnInteracted -= _resourcesModel.AddResource;
    }
}
