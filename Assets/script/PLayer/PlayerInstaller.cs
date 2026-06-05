using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerInstaller : MonoBehaviour
{
    [SerializeField] private PlayerInput input;
    [SerializeField] private PlayerView view;

    [Header("Movement")]
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 6f;
    [SerializeField] private float gravity = 20f;

    private PlayerMotor _motor;

    private void Awake()
    {
        var controller = GetComponent<CharacterController>();

        _motor = new PlayerMotor(controller, transform, speed, jumpForce, gravity);

        input.OnMove += _motor.SetMoveInput;
        input.OnLook += view.SetLookInput;
        input.OnJump += _motor.RequestJump;
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        _motor.Tick();
    }
}