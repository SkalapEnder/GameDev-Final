using System.Collections.Generic;
using UnityEngine;

public class WeaponSystem : MonoBehaviour
{
    [SerializeField] private WeaponData pistolData;
    [SerializeField] private WeaponAnimator pistolAnim;
    [SerializeField] private GameObject pistolObject;

    [SerializeField] private WeaponData shotgunData;
    [SerializeField] private WeaponAnimator shotgunAnim;
    [SerializeField] private GameObject shotgunObject;

    [SerializeField] private TestWeapon tester;
    private InputManager inputManager;

    [SerializeField] private float timeToChange = 2f;
    private float timer = 0;
    

    public WeaponData WeaponData { get; set; }

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
    }

    private void Update()
    {
        //if (inputManager.onFoot.Primary.triggered && timer < 0)
        //{
        //    if (!tester.weaponAnimator.Remove()) return;
        //    tester.weaponAnimator.weaponAnimator.SetTrigger("Remove");
        //    tester.weaponAnimator.weaponAnimator.SetBool("CanShoot", false);

        //    tester.SetWeapon(pistolAnim, pistolData);
        //    pistolObject.SetActive(true);

        //    shotgunObject.SetActive(false);

        //    timer = timeToChange;
        //}

        //if (inputManager.onFoot.Secondary.triggered && timer < 0)
        //{
        //    if (!tester.weaponAnimator.Remove()) return;
        //    tester.weaponAnimator.weaponAnimator.SetTrigger("Remove");
        //    tester.weaponAnimator.weaponAnimator.SetBool("CanShoot", false);

        //    tester.SetWeapon(shotgunAnim, shotgunData);
        //    shotgunObject.SetActive(false);

        //    pistolObject.SetActive(false);
        //    timer = timeToChange;
        //}
        timer -= Time.deltaTime;
    }
}
