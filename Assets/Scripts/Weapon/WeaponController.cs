using System;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    public event Action<StatChanged> OnStatChanged;

    [Header("References")]
    [SerializeField] private Camera cam;
    [SerializeField] private InputManager inputManager;
    [SerializeField] private WeaponAnimator weapon; // current equipped weapon

    [Header("Shooting")]
    [SerializeField] private float maxRange = 100f;
    [SerializeField] private float fireRate = 1f;
    private float nextFireTime;
    [SerializeField] private bool InfiniteGrenades = false;

    [Header("Weapon Data (set from WeaponData)")]
    private float weaponDamage;
    private int maxAmmo;
    private int bulletInShot;
    private int currentAmmo;
    private float spreadAngle;
    private float shotForce;
    [SerializeField] private int maxGrenades = 4;
    private int currentGrenades = 4;

    // per-weapon saved ammo
    private int currPistolAmmo = 15;
    private int currShotgunAmmo = 6;

    public int MaxAmmo => maxAmmo;
    public int CurrentAmmo => currentAmmo;
    public int CurrentGrenades => currentGrenades;

    [Header("Impact VFX")]
    [SerializeField] private ParticleSystem metalSparks;
    [SerializeField] private ParticleSystem concreteDust;
    [SerializeField] private ParticleSystem bloodDrops;
    [SerializeField] private ParticleSystem woodNails;
    [SerializeField] private ParticleSystem dirtParts;
    [SerializeField] private ParticleSystem tileParts;
    [SerializeField] private float impactLife = 1.2f;
    [SerializeField] float rayOffset = -0.25f;
    [SerializeField] LayerMask hitMask;

    [SerializeField] GameObject bulletHolePrefab;
    [SerializeField] float decalOffset = 0.001f;
    [SerializeField] float decalLife = 15f;

    public bool isReloading;

    [SerializeField] float debugLife = 2f;

    [Header("Grenades")]
    [SerializeField] GameObject grenadePrefab;
    [SerializeField] Transform grenadeSpawnPoint;
    [SerializeField] float throwForce = 12f;
    [SerializeField] float grenadeCooldown = 0.5f;

    float nextGrenadeTime;


    void OnEnable()
    {
        PlayerHealth.OnHealthChanged += HandleHealth;
    }

    void OnDisable()
    {
        PlayerHealth.OnHealthChanged -= HandleHealth;
    }

    void HandleHealth(int current, int max)
    {
        // do something
    }

    void Awake()
    {
        if (inputManager == null) inputManager = GetComponent<InputManager>();
        if (cam == null) cam = Camera.main;
    }

    // --- Event helpers (NO spam, fires only if changed) ---
    void Notify(int current, int grenades, int max)
        => OnStatChanged?.Invoke(new StatChanged(current, grenades, max));

    void SetCurrentAmmo(int value)
    {
        value = Mathf.Clamp(value, 0, maxAmmo);
        if (currentAmmo == value) return;
        currentAmmo = value;
        Notify(currentAmmo, currentGrenades, maxAmmo);
    }

    void SetMaxAmmo(int value)
    {
        value = Mathf.Max(0, value);
        if (maxAmmo == value) return;
        maxAmmo = value;

        // clamp current ammo to new max
        if (currentAmmo > maxAmmo) currentAmmo = maxAmmo;

        Notify(currentAmmo, currentGrenades, maxAmmo);
    }

    void SetGrenades(int value)
    {
        value = Mathf.Clamp(value, 0, maxGrenades);
        if (currentGrenades == value) return;
        currentGrenades = value;
        Notify(currentAmmo, currentGrenades, maxAmmo);
    }

    public void PushAllStatsToUI()
    {
        Notify(currentAmmo, currentGrenades, maxAmmo);
    }

    public void SetWeapon(WeaponAnimator weaponAnimator, WeaponData data)
    {
        if (weapon != null)
        {
            if (weapon.WeaponType == WeaponType.Pistol) currPistolAmmo = currentAmmo;
            else if (weapon.WeaponType == WeaponType.Shotgun) currShotgunAmmo = currentAmmo;
        }

        weapon = weaponAnimator;

        if (data.type == WeaponType.Shotgun)
            currentAmmo = currShotgunAmmo;
        else if (data.type == WeaponType.Pistol)
            currentAmmo = currPistolAmmo;

        weaponDamage = data.damage;
        bulletInShot = data.bulletInShot;
        spreadAngle = data.spreadAngle;
        shotForce = data.force;

        SetMaxAmmo(data.maxAmmo);
        SetCurrentAmmo(currentAmmo);

        isReloading = false;
        nextFireTime = 0f;

        PushAllStatsToUI();
    }

    void Update()
    {
        if (weapon == null || inputManager == null) return;

        if (inputManager.onFoot.Attack.triggered)
        {
            if (isReloading && weapon.WeaponType == WeaponType.Shotgun && weapon.weaponAnimator != null)
            {
                weapon.weaponAnimator.SetBool("CanStopReload", true);
                return;
            }

            TryShoot();
        }

        if (inputManager.onFoot.Reload.triggered)
        {
            Reload();
        }

        if(inputManager.onFoot.Grenade.triggered)
        {
            ThrowGrenade();
        }
    }

    void TryShoot()
    {
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;
        if (Time.time < nextFireTime) return;

        if (currentAmmo <= 0)
        {
            weapon.EmptySound();
            return;
        }

        if (!weapon.CanShoot()) return;

        nextFireTime = Time.time + fireRate;
        Shoot();
    }

    void Shoot()
    {
        nextFireTime = fireRate;
        SetCurrentAmmo(currentAmmo - 1);

        weapon.weaponAnimator.SetTrigger("Shoot");

        int entityLayer = LayerMask.NameToLayer("Entity");
        int ragdollLayer = LayerMask.NameToLayer("Ragdoll");

        Vector3 origin = cam.transform.position - cam.transform.forward * rayOffset;
        int pellets = Mathf.Max(1, bulletInShot);

        for (int i = 0; i < pellets; i++)
        {
            Vector3 dir = GetSpreadDirection(cam.transform, spreadAngle);

            if (Physics.Raycast(origin, dir, out RaycastHit hit, maxRange, hitMask))
            {
                SpawnImpact(hit);

                int hitLayer = hit.collider.gameObject.layer;

                if (hitLayer != entityLayer && hitLayer != ragdollLayer)
                    SpawnDecal(hit);

                if (GameManager.Instance != null && GameManager.Instance.DebugMode)
                    Debug.DrawLine(origin, hit.point, Color.green, debugLife);

                if (hitLayer == entityLayer)
                {
                    var hp = hit.collider.GetComponentInParent<EnemyHealth>();
                    if (hp != null)
                    {
                        hp.TakeDamage(weaponDamage);

                        if (hp.IsDead)
                        {
                            var ragdoll = hit.collider.GetComponentInParent<RagdollEnabler>();
                            if (ragdoll != null && !ragdoll.IsRagdolling)
                            {
                                Vector3 impulse = dir.normalized * shotForce;            // tune shotForce for ragdoll
                                impulse += Vector3.up * (shotForce * 0.15f);             // small lift feels better

                                ragdoll.EnableRagdoll(impulse, hit.point);
                            }
                        }
                    }
                }

                Rigidbody rb = hit.collider.attachedRigidbody;
                if (rb != null)
                    rb.AddForceAtPosition(dir * shotForce, hit.point, ForceMode.Impulse);
            }

            Debug.DrawRay(origin, dir * maxRange, Color.red, 2.5f);
        }
    }

    void SpawnImpact(RaycastHit hit)
    {
        ParticleSystem prefab = null;
        int layer = hit.collider.gameObject.layer;

        if (layer == LayerMask.NameToLayer("Metal")) prefab = metalSparks;
        else if (layer == LayerMask.NameToLayer("Concrete")) prefab = concreteDust;
        else if (layer == LayerMask.NameToLayer("Tile")) prefab = concreteDust;
        else if (layer == LayerMask.NameToLayer("Flesh")) prefab = bloodDrops;
        else if (layer == LayerMask.NameToLayer("Wood")) prefab = woodNails;
        else if (layer == LayerMask.NameToLayer("Grass")) prefab = dirtParts;
        else if (layer == LayerMask.NameToLayer("Entity") ||
                 layer == LayerMask.NameToLayer("Ragdoll")) prefab = bloodDrops;
        else prefab = concreteDust;

        if (prefab == null) return;

        ParticleSystem fx = Instantiate(prefab, hit.point, Quaternion.LookRotation(hit.normal));
        Destroy(fx.gameObject, impactLife);
    }

    void Reload()
    {
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;

        if (weapon.weaponAnimator == null) return;

        if (currentAmmo >= maxAmmo)
        {
            weapon.weaponAnimator.SetBool("CanStopReload", true);
            return;
        }

        weapon.weaponAnimator.SetTrigger("Reload");
        isReloading = true;
    }

    public void Pickup()
    {
        if (weapon?.weaponAnimator == null) return;
        weapon.weaponAnimator.SetTrigger("Pickup");
    }

    // Call this from an animation event at the END of reload
    public void ReloadFinished()
    {
        if (weapon.WeaponType != WeaponType.Shotgun)
            SetCurrentAmmo(maxAmmo); // setter -> event

        isReloading = false;

        if (weapon?.weaponAnimator != null)
            weapon.weaponAnimator.SetBool("CanStopReload", true);
    }

    // Animation event: shotgun inserts one shell
    public void ShotgunInsertShell()
    {
        if (currentAmmo < maxAmmo)
            SetCurrentAmmo(currentAmmo + 1);

        // no Debug.Log spam; UI gets the event
    }

    // Example grenade usage/pickup
    public void UseGrenade()
    {
        if (currentGrenades <= 0) return;
        SetGrenades(currentGrenades - 1);
    }

    public void AddGrenade(int amount)
    {
        if (amount <= 0) return;
        SetGrenades(currentGrenades + amount);
    }

    public void ThrowGrenade()
    {
        if (Time.time < nextGrenadeTime) return;
        if (currentGrenades <= 0) return;
        if (GameManager.Instance.State != GameManager.GameState.Playing) return;

        nextGrenadeTime = Time.time + grenadeCooldown;

        // Consume grenade (fires UI event)
        SetGrenades((InfiniteGrenades ? currentGrenades : currentGrenades - 1));

        // Spawn grenade
        Transform spawn = grenadeSpawnPoint != null ? grenadeSpawnPoint : cam.transform;

        GameObject g = Instantiate(
            grenadePrefab,
            spawn.position + cam.transform.forward * 0.5f,
            Quaternion.identity
        );

        // Physics throw
        Rigidbody rb = g.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            Vector3 dir = cam.transform.forward + Vector3.up * 0.15f;
            rb.AddForce(dir.normalized * throwForce, ForceMode.Impulse);
        }
    }


    void SpawnDecal(RaycastHit hit)
    {
        Quaternion rot = Quaternion.LookRotation(-hit.normal);

        GameObject decal = Instantiate(
            bulletHolePrefab,
            hit.point + hit.normal * decalOffset,
            rot,
            hit.collider.transform
        );

        decal.transform.Rotate(0f, 0f, UnityEngine.Random.Range(0f, 360f));
        Destroy(decal, decalLife);
    }

    Vector3 GetSpreadDirection(Transform camT, float spreadDeg)
    {
        if (spreadDeg <= 0f) return camT.forward;

        Vector2 p = UnityEngine.Random.insideUnitCircle;
        float k = Mathf.Tan(spreadDeg * Mathf.Deg2Rad);

        Vector3 dir = (camT.forward + camT.right * (p.x * k) + camT.up * (p.y * k)).normalized;
        return dir;
    }
}
