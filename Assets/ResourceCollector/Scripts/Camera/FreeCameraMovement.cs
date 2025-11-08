using UnityEngine;
using UnityEngine.EventSystems;

public class FreeCameraMovement : MonoBehaviour
{
    [SerializeField] private float _dragSpeed = 5f;

    private Camera _camera;

    private Vector3 _dragOrigin;
    private bool _isDragging;

    private bool _isMobile;

    public void Initialize(bool isMobile)
    {
        _isMobile = isMobile;

        _camera = GetComponent<Camera>();
    }

    private void Update()
    {
        // Добавляем проверку, не над UI ли курсор
        if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        if (_isMobile)
            HandleTouchInput();
        else
            HandleMouseInput();
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(1)) 
        {
            _dragOrigin = Input.mousePosition;
            _isDragging = true;
        }

        if (Input.GetMouseButtonUp(1))
            _isDragging = false;

        if (_isDragging)
        {
            Vector3 difference = _camera.ScreenToViewportPoint(Input.mousePosition - _dragOrigin);
            Vector3 move = new Vector3(-difference.x * _dragSpeed, 0, -difference.y * _dragSpeed);
            Move(move);
            _dragOrigin = Input.mousePosition;
        }
    }

    private void HandleTouchInput()
    {
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);

            if (touch.phase == TouchPhase.Moved)
            {
                Vector3 move = new Vector3(-touch.deltaPosition.x, 0, -touch.deltaPosition.y) * (_dragSpeed / 100f);
                Move(move);
            }
        }
    }

    private void Move(Vector3 direction)
    {
        Vector3 newPosition = transform.position + direction;
        transform.position = newPosition;
    }
}

