using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float _moveSpeed = 5f;
    [SerializeField] private float _accelerationTime = 0.12f;
    [SerializeField] private float _decelerationTime = 0.35f;
    [SerializeField] private float _idleBobAmplitude = 0.025f;
    [SerializeField] private float _idleBobFrequency = 0.8f;
    [SerializeField] private float _idleBobBlendTime = 0.4f;

    private CharacterController _characterController;
    private Vector3 _movementVelocity;
    private Vector3 _velocityDamping;
    private float _idleBobBlend;
    private float _idleBobBlendDamping;
    private float _previousIdleBobOffset;

    private void Awake()
    {
        _characterController = GetComponent<CharacterController>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        Vector2 input = keyboard == null
            ? Vector2.zero
            : new Vector2(
                (keyboard.dKey.isPressed ? 1f : 0f) - (keyboard.aKey.isPressed ? 1f : 0f),
                (keyboard.wKey.isPressed ? 1f : 0f) - (keyboard.sKey.isPressed ? 1f : 0f));
        float verticalInput = keyboard == null
            ? 0f
            : (keyboard.spaceKey.isPressed ? 1f : 0f) -
              (keyboard.leftCtrlKey.isPressed ? 1f : 0f);

        Vector3 movement = transform.right * input.x
            + transform.forward * input.y
            + Vector3.up * verticalInput;
        movement = Vector3.ClampMagnitude(movement, 1f);

        Vector3 targetVelocity = movement * _moveSpeed;
        float smoothTime = targetVelocity.sqrMagnitude < _movementVelocity.sqrMagnitude
            ? _decelerationTime
            : _accelerationTime;
        _movementVelocity = Vector3.SmoothDamp(
            _movementVelocity,
            targetVelocity,
            ref _velocityDamping,
            Mathf.Max(0.01f, smoothTime));

        bool isStationary = movement == Vector3.zero && _movementVelocity.sqrMagnitude < 0.0001f;
        _idleBobBlend = Mathf.SmoothDamp(
            _idleBobBlend,
            isStationary ? 1f : 0f,
            ref _idleBobBlendDamping,
            Mathf.Max(0.01f, _idleBobBlendTime));

        float idleBobOffset = Mathf.Sin(Time.time * _idleBobFrequency * Mathf.PI * 2f)
            * _idleBobAmplitude
            * _idleBobBlend;
        float idleBobDelta = idleBobOffset - _previousIdleBobOffset;
        _previousIdleBobOffset = idleBobOffset;

        _characterController.Move(
            _movementVelocity * Time.deltaTime + Vector3.up * idleBobDelta);
    }
}
