using UnityEngine;

public class PlayerMotor
{
    private readonly CharacterController _controller;
    private readonly Transform _transform;

    private Vector2 _moveInput;
    private readonly float _speed;
    private readonly float _jumpForce;
    private readonly float _gravity;

    private float _verticalVelocity;
    private bool _jumpRequested;

    public PlayerMotor(CharacterController controller, Transform transform,
                       float speed, float jumpForce, float gravity)
    {
        _controller = controller;
        _transform = transform;
        _speed = speed;
        _jumpForce = jumpForce;
        _gravity = gravity;
    }

    public void SetMoveInput(Vector2 input) => _moveInput = input;

    // Вызывается из PlayerInstaller при нажатии Space.
    // Флаг а не прямой вызов — так прыжок не пропадёт если Input и Tick
    // оказались в разных кадрах.
    public void RequestJump() => _jumpRequested = true;

    public void Tick()
    {
        // Гравитация и прыжок.
        //
        // CharacterController не использует Rigidbody — у него своя вертикаль.
        // isGrounded проверяет касание земли через внутренний raycast контроллера.
        // Небольшой отрицательный _verticalVelocity когда на земле нужен чтобы
        // isGrounded не мигал каждый кадр (стандартная практика).
        if (_controller.isGrounded)
        {
            if (_verticalVelocity < 0f)
                _verticalVelocity = -2f;

            if (_jumpRequested)
                _verticalVelocity = _jumpForce;
        }

        _jumpRequested = false;
        _verticalVelocity -= _gravity * Time.deltaTime;

        Vector3 horizontal = (_transform.forward * _moveInput.y +
                              _transform.right * _moveInput.x) * _speed;

        // Горизонталь и вертикаль — одним Move.
        // horizontal.y не трогаем, добавляем вертикаль отдельным компонентом.
        Vector3 motion = horizontal + Vector3.up * _verticalVelocity;
        _controller.Move(motion * Time.deltaTime);
    }
}