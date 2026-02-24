using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Audio;

public class TestWeapon : MonoBehaviour
{
    [SerializeField] private Camera cam;
    public WeaponAnimator weaponAnimator;
    private InputManager inputManager;

    [SerializeField] float maxRange = 100f;
    [SerializeField] float fireRate = 10f;
    private float nextFireTime;

    private float weaponDamage;
    private int maxAmmo;
    private int bulletInShot;
    private int currentAmmo = 0;

    [SerializeField] private ParticleSystem metalSparks;
    [SerializeField] private ParticleSystem concreteDust;

    private Ray ray;
    private RaycastHit hit;

    public bool isReloading = false;

    private void Start()
    {
        inputManager = GetComponent<InputManager>();
    }

    public void SetWeapon(WeaponAnimator animator, WeaponData data)
    {
        weaponAnimator = animator;

        weaponDamage = data.damage;
        maxAmmo = data.maxAmmo;
        bulletInShot = data.bulletInShot;
    }

    public WeaponAnimator GetWeaponAnimator() => weaponAnimator;

    void TryShoot()
    {
        if (Time.time < nextFireTime) return;
        nextFireTime = Time.time + 1f / fireRate;

        if (!weaponAnimator.weaponAnimator.GetBool("CanShoot")) return;

        Shoot();
    }

    public void Shoot()
    {
        weaponAnimator.weaponAnimator.SetTrigger("Shoot");

        if(Physics.Raycast(cam.transform.position, cam.transform.forward, out hit, maxRange = 100f))
        {
            ParticleSystem impact = null;
            LayerMask layer = hit.transform.gameObject.layer;
            if (layer == LayerMask.NameToLayer("Metal"))
            {
                impact = Instantiate(metalSparks, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 2f);
            }
            else if (layer == LayerMask.NameToLayer("Concrete"))
            {
                impact = Instantiate(concreteDust, hit.point, Quaternion.LookRotation(hit.normal));
                Destroy(impact, 2f);
            }

        }
    }

    public void Reload()
    {
        weaponAnimator.weaponAnimator.SetTrigger("Reload");
        isReloading = true;
    }

    public void Pickup()
    {
        weaponAnimator.weaponAnimator.SetTrigger("Pickup");
    }

    private void Update()
    {
        if (weaponAnimator != null)
        {
            if (inputManager.onFoot.Attack.triggered)
            {
                if (isReloading) weaponAnimator.weaponAnimator.SetBool("CanStopReload", true);
                TryShoot();
            }
            if (inputManager.onFoot.Reload.triggered)
                Reload();
        }
    }
}
