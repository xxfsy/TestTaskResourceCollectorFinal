using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class DefaultInput : IDisposable
{
    public event Action<Vector3> OnMovePressed;
    public event Action<BuildingView> OnInteractPressed;

    private InputSystem_Actions _gameInput;

    private Camera _mainCamera;

    public DefaultInput(InputSystem_Actions gameInput, Camera mainCamera)
    {
        _gameInput = gameInput;

        _mainCamera = mainCamera;

        Subscribe();
    }

    public void Dispose()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        _gameInput.Enable(); 

        _gameInput.Player.Click.performed += OnClickPerformed; 
    }

    private void Unsubscribe()
    {
        _gameInput.Player.Click.performed -= OnClickPerformed;  

        _gameInput.Disable(); 
    }

    private void OnClickPerformed(InputAction.CallbackContext obj)
    {
        // Добавляем проверку, не над UI ли курсор. Тут вызывается Warning
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Vector2 mousePosition = _gameInput.Player.Point.ReadValue<Vector2>();
        Ray ray = _mainCamera.ScreenPointToRay(mousePosition);

        if (Physics.Raycast(ray.origin, ray.direction, out RaycastHit hit))
        {
            if (hit.collider.TryGetComponent(out BuildingView buildingView))
            {
                OnInteractPressed?.Invoke(buildingView);
                OnMovePressed?.Invoke(buildingView.PositionForGatheringPlayer.position);
            }
            else
            {
                OnMovePressed?.Invoke(hit.point);
            }
        }
    }
}
