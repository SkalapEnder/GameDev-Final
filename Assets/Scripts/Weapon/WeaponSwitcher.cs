using UnityEngine;

public class WeaponSwitcher : MonoBehaviour
{
    [Header("Weapons (pre-placed in scene)")]
    [SerializeField] GameObject pistolGO;
    [SerializeField] GameObject shotgunGO;

    [Header("Animators")]
    [SerializeField] WeaponAnimator pistolAnimator;
    [SerializeField] WeaponAnimator shotgunAnimator;

    [Header("Controller")]
    [SerializeField] WeaponController weaponController;
    [SerializeField] InputManager inputManager;

    WeaponAnimator current;

    void Awake()
    {
        if (!inputManager) inputManager = GetComponent<InputManager>();
        if (!weaponController) weaponController = GetComponent<WeaponController>();

        // Start with pistol
        EquipPistol();
    }

    public void EquipPistol()
    {
        if (current == pistolAnimator) return;
        if (current != null && !current.CanRemove()) return;

        pistolGO.SetActive(true);
        shotgunGO.SetActive(false);

        current = pistolAnimator;

        weaponController.SetWeapon(pistolAnimator, pistolGO.GetComponent<WeaponDataHolder>().data);

        pistolAnimator.weaponAnimator.SetTrigger("Pickup");
    }

    public void EquipShotgun()
    {
        if (current == shotgunAnimator) return;
        if (current != null && !current.CanRemove()) return;


        pistolGO.SetActive(false);
        shotgunGO.SetActive(true);

        current = shotgunAnimator;

        weaponController.SetWeapon(shotgunAnimator, shotgunGO.GetComponent<WeaponDataHolder>().data);

        shotgunAnimator.weaponAnimator.SetTrigger("Pickup");
    }
}
