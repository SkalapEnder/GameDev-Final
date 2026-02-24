using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private PlayerInput playerInput;
    public PlayerInput.OnFootActions onFoot;
    private PlayerMotor motor;
    private PlayerLook look;
    private WeaponSwitcher switcher;

    void Awake()
    {
        playerInput = new PlayerInput();
        onFoot = playerInput.OnFoot;
        motor = GetComponent<PlayerMotor>();
        look = GetComponent<PlayerLook>();
        switcher = GetComponent<WeaponSwitcher>();

        onFoot.Jump.performed += ctx => motor.Jump();

        onFoot.Crouch.performed += ctx => motor.SetCrouch(true);
        onFoot.Crouch.canceled += ctx => motor.SetCrouch(false);

        onFoot.Sprint.performed += ctx => motor.SetSprint(true);
        onFoot.Sprint.canceled += ctx => motor.SetSprint(false);

        onFoot.Primary.performed += ctx => switcher.EquipPistol();
        onFoot.Secondary.performed += ctx => switcher.EquipShotgun();

        //onFoot.Flashlight.performed += ctx => look.ToggleFlashlight();
    }

    void FixedUpdate()
    {
        if (GameManager.Instance.State == GameManager.GameState.Playing)
            motor.ProcessMove(onFoot.Move.ReadValue<Vector2>());
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if(!Cursor.visible) Cursor.lockState = CursorLockMode.None;
            else Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = !Cursor.visible;
        }
    }

    private void LateUpdate()
    {
        if (GameManager.Instance.State == GameManager.GameState.Playing)
        {
            look.ProcessLook(onFoot.Look.ReadValue<Vector2>());
            look.ProcessRoll(onFoot.Move.ReadValue<Vector2>().x, onFoot.Look.ReadValue<Vector2>().x);

            if (onFoot.Flashlight.triggered) look.ToggleFlashlight();
        }

        
    }

    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}
