using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float Speed;
    public float DashSpeed;
    public float DashDuration;
    public float DashCooldown;

    public Camera MainCamera;

    private Vector2 _move;
    private bool _isDashing;
    private float _dashTimeLeft;
    private float _dashCooldownTimer;
    private Vector3 _dashDirection;

    public void OnMove(InputAction.CallbackContext context)
    {
        _move = context.ReadValue<Vector2>();
    }

    public void OnDash(InputAction.CallbackContext context)
    {
        if (!context.performed) return;
        if (_isDashing) return;
        if (_dashCooldownTimer > 0f) return;

        _isDashing = true;
        _dashTimeLeft = DashDuration;
        _dashCooldownTimer = DashCooldown;

        _dashDirection = _dashDirection = transform.forward;
    }

    void Update()
    {
        UpdateDash();
        Move();
        RotateTowardsMouse();
    }

    public void Move()
    {
        if (_isDashing)
            return;

        Vector3 movement = new Vector3(_move.x, 0f, _move.y);
        transform.Translate(movement * Speed * Time.deltaTime, Space.World);
    }

    void RotateTowardsMouse()
    {
        Ray ray = MainCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);

            Vector3 direction = mouseWorldPosition - transform.position;
            direction.y = 0f;

            if (direction.sqrMagnitude > 0.001f)
            {
                transform.rotation = Quaternion.LookRotation(direction);
            }
        }
    }

    void UpdateDash()
    {
        if (_dashCooldownTimer > 0f)
            _dashCooldownTimer -= Time.deltaTime;

        if (!_isDashing)
            return;

        transform.Translate(
            _dashDirection * DashSpeed * Time.deltaTime,
            Space.World
        );

        _dashTimeLeft -= Time.deltaTime;

        if (_dashTimeLeft <= 0f)
        {
            _isDashing = false;
        }
    }
}
