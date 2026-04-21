using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float gravity = -9.81f;
    [SerializeField] private float jumpVelocity = 5f;

    [Header("AIM movement")]
    [SerializeField] private float moveSpeedAimed = 2f;
    [SerializeField] private float rotationSpeedAimed = 5f;
    [SerializeField] private Transform aimTrack;
    [SerializeField] private float maxAimHeight = 2f;
    [SerializeField] private float minAimHeight = -1f;

    [Header("Combat")]
    [SerializeField] private PlayerMeleeCombat meleeCombat;
    
    public event Action OnJumpEvent;
    public event Action<PlayerState> OnStateUpdated;
    
    private Vector2 _moveInput;
    private Vector2 _lookInput;
    private Vector3 _camForward;
    private Vector3 _camRight;
    private Vector3 _moveDirection;
    private CharacterController _characterController;
    private Quaternion _targetRotation;
    private Vector3 _velocity;
    private Vector3 _defaultAimTrackerPosition;
    private Vector3 _tempAimTrackerPosition;

    private PlayerState _currentState;

    // Use the built-in isGrounded property of the CharacterController
    public bool IsGrounded() => _characterController.isGrounded;
    public Vector3 GetPlayerVelocity() => _velocity;
    
    void Start()
    {
        _characterController = GetComponent<CharacterController>();

        _currentState = PlayerState.EXPLORE;
        OnStateUpdated?.Invoke(_currentState);

        _defaultAimTrackerPosition = aimTrack.localPosition;
    }

    void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive)
        {
            _velocity = Vector3.zero;
            return;
        }

        if(_currentState == PlayerState.EXPLORE)
        {
            CalculateMovementExplore();
            aimTrack.localPosition = _defaultAimTrackerPosition;
        }
        else if(_currentState == PlayerState.AIM)
        {
            CalculateMovementAim();
            UpdateAimTrack();
        }

        _characterController.Move(_velocity * Time.deltaTime);
    }

    private void FixedUpdate()
    {
        // CharacterController.isGrounded updates automatically during the Move() call
        if(_characterController.isGrounded && _velocity.y < 0)
        {
            _velocity.y = -0.2f;
        }
    }

    public void OnMove(InputValue value) => _moveInput = value.Get<Vector2>();
    public void OnLook(InputValue value) => _lookInput = value.Get<Vector2>();

    public void OnJump()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

        // Uses the built-in grounded check
        if(_characterController.isGrounded)
        {
            _velocity.y = jumpVelocity;
            OnJumpEvent?.Invoke(); 
        }
    }

    public void OnAim(InputValue value)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;

        _currentState = value.isPressed ? PlayerState.AIM : PlayerState.EXPLORE;
        
        if(_currentState == PlayerState.AIM)
        {
            _camForward = playerCamera.transform.forward;
            _camForward.y = 0;
            _camForward.Normalize();
            transform.rotation = Quaternion.LookRotation(_camForward);
        }
        
        OnStateUpdated?.Invoke(_currentState);
    }

    private void CalculateMovementExplore()
    {
        _camForward = playerCamera.transform.forward;
        _camRight = playerCamera.transform.right;
        _camForward.y = 0;
        _camRight.y = 0;
        _camForward.Normalize();
        _camRight.Normalize();

        _moveDirection = _camRight * _moveInput.x + _camForward * _moveInput.y;

        if (_moveDirection.sqrMagnitude > 0.01f)
        {
            _targetRotation = Quaternion.LookRotation(_moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, _targetRotation, rotationSpeed * Time.deltaTime);
        }

        _velocity = _velocity.y * Vector3.up + moveSpeed * _moveDirection;
        _velocity.y += gravity * Time.deltaTime;
    }

    private void CalculateMovementAim()
    {
        transform.Rotate(Vector3.up, rotationSpeedAimed * _lookInput.x * Time.deltaTime);
        _moveDirection = _moveInput.x * transform.right + _moveInput.y * transform.forward;

        _velocity = _velocity.y * Vector3.up + moveSpeedAimed * _moveDirection;
        _velocity.y += gravity * Time.deltaTime;
    }

    private void UpdateAimTrack()
    {
        _tempAimTrackerPosition = aimTrack.localPosition;
        _tempAimTrackerPosition.y += _lookInput.y * rotationSpeedAimed * Time.deltaTime;
        _tempAimTrackerPosition.y = Mathf.Clamp(_tempAimTrackerPosition.y, minAimHeight, maxAimHeight);
        aimTrack.localPosition = _tempAimTrackerPosition;
    }

    public void OnAttack(InputValue value)
    {
        if (value.isPressed && meleeCombat != null)
        {
            meleeCombat.PerformAttack();
        }
    }
}