using UnityEngine;

[RequireComponent(typeof(PlayerInteract),typeof(PlayerLook),typeof(PlayerMotor))]
public class Player : MonoBehaviour
{
    [SerializeField] private PlayerLook look;
    [SerializeField] private PlayerMotor motor;
    [SerializeField] private PlayerInteract interact;
    [SerializeField] private PlayerAnimation animation;

    [SerializeField] private WeaponWallAvoidance weaponWallAvoidance;

    public PlayerLook Look => look;
    public PlayerMotor Motor => motor;
    public PlayerInteract Interact => interact;
    public PlayerAnimation Animation => animation;

    private void Awake()
    {
        look = GetComponent<PlayerLook>();
        motor = GetComponent<PlayerMotor>();
        interact = GetComponent<PlayerInteract>();
        animation = GetComponent<PlayerAnimation>();
    }

}
