using Unity.Cinemachine;
using UnityEngine;

public class WeaponAnimator : MonoBehaviour
{
    [Header("Animator")]
    public Animator weaponAnimator;
    [SerializeField] WeaponController controller;

    [Header("Audio")]
    [SerializeField] protected AudioSource audioSource;
    [SerializeField] protected AudioClip emptySound;
    [SerializeField] protected AudioClip shootSound;
    [SerializeField] protected AudioClip pickupSound;
    [SerializeField] protected AudioClip[] reloadSounds;

    protected int reloadPhase = 0;

    [SerializeField] private AudioClip[] cockSounds;
    private int cockPhase = 0;

    [Header("VFX")]
    [SerializeField] protected ParticleSystem shellEjector;
    [SerializeField] protected ParticleSystem muzzleEffect;

    [Header("Camera")]
    [SerializeField] protected CinemachineImpulseSource impulse;

    [Header("Weapon")]
    [SerializeField] private WeaponType weaponType;
    [SerializeField] private float recoilAmount = 0.5f;

    public WeaponType WeaponType => weaponType;

    // Optional: if you want pitch recoil (your PlayerLook recoilOffset idea)
    [SerializeField] private PlayerLook look;

    private void Awake()
    {
        if(controller == null)
            controller = GameObject.FindGameObjectWithTag("Player").GetComponent<WeaponController>();
    }

    public void EmptySound()
    {
        if (audioSource && emptySound && weaponAnimator.GetBool("CanShoot")) audioSource.PlayOneShot(emptySound);
    }

    // Called by animation event on Shoot, or by controller (your choice)
    public void ShootFX()
    {
        if (muzzleEffect) muzzleEffect.Play();
        if (audioSource && shootSound) audioSource.PlayOneShot(shootSound);

        if (impulse) impulse.GenerateImpulse();

        if (look != null)
            look.AddRecoil(recoilAmount);

        weaponAnimator.SetBool("CanStopReload", false);
    }

    public void ShootEnd() => weaponAnimator.SetBool("CanRemove", true);

    public void ReloadStart() => weaponAnimator.SetBool("CanRemove", false);

    // Called by animation event during reload timeline
    public void ReloadStep()
    {
        weaponAnimator.SetBool("CanShoot", false);
        weaponAnimator.SetBool("CanRemove", false);

        // Shotgun = shell-by-shell reload
        if (weaponType == WeaponType.Shotgun)
        {
            if (reloadSounds != null && reloadSounds.Length > 0 && audioSource)
            {
                audioSource.PlayOneShot(reloadSounds[Random.Range(0, reloadSounds.Length)]);
                
            }

            controller.ShotgunInsertShell();
            return;
        }

        // Magazine weapons (pistol, rifle, etc.)
        if (reloadSounds != null && reloadSounds.Length > 0 && audioSource)
        {
            audioSource.PlayOneShot(reloadSounds[reloadPhase]);
            reloadPhase = (reloadPhase + 1) % reloadSounds.Length;

            // When finished full reload sequence, allow shooting again
            if (reloadPhase == 0)
                weaponAnimator.SetBool("CanShoot", true);
        }
    }

    public void ReloadPreEnd()
    {
        if(controller.CurrentAmmo >= controller.MaxAmmo)
            weaponAnimator.SetBool("CanStopReload", true);
    }

    public void ReloadEnd()
    {
        weaponAnimator.SetBool("CanShoot", true);
        weaponAnimator.SetBool("CanRemove", true);
        if (controller.CurrentAmmo < controller.MaxAmmo) weaponAnimator.SetBool("CanStopReload", false);
        if (controller != null) controller.ReloadFinished();
        else Debug.LogError("Controller wasn't assigned to animator!");
    }


    // Called by animation event at the end of pickup
    public void Pickup_End()
    {
        weaponAnimator.SetBool("CanShoot", true);
        weaponAnimator.SetBool("CanRemove", true);
    }

    // Called by animation event at the start of pickup
    public void PickupFX()
    {
        if (audioSource && pickupSound) audioSource.PlayOneShot(pickupSound);
        weaponAnimator.SetBool("CanShoot", true);
        weaponAnimator.SetBool("CanRemove", true);
    }

    public void Eject()
    {
        if (shellEjector) shellEjector.Play();
    }

    public void Cock()
    {
        if (weaponType == WeaponType.Pistol) return;
        if (cockSounds == null || cockSounds.Length == 0 || audioSource == null) return;

        audioSource.PlayOneShot(cockSounds[cockPhase]);
        cockPhase = (cockPhase + 1) % cockSounds.Length;
    }

    public bool CanShoot()
    {
        return weaponAnimator != null && weaponAnimator.GetBool("CanShoot");
    }

    public bool CanRemove()
    {
        return weaponAnimator != null && weaponAnimator.GetBool("CanRemove");
    }
}
