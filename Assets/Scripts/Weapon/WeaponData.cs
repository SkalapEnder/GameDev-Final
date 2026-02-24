using UnityEngine;

public enum WeaponType
{
    Pistol,
    Shotgun,
}

[CreateAssetMenu(fileName = "Weapon Data", menuName = "Assets/Weapon Data")]
public class WeaponData : ScriptableObject
{
    [Header("Damage & Speed")]
    public float damage = 1f;
    public float fireRate = 1f;
    public float force = 1f;

    [Header("Viewmodel")]
    public float impulse = 0f;
    public WeaponType type;

    [Header("Ammo")]
    public int maxAmmo = 1;
    public int bulletInShot = 1;

    [Header("Accuracy")]
    public float spreadAngle = 1.5f;
}
