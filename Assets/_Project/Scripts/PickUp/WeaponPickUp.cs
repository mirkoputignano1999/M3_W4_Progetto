using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WeaponPickup : PickupEffects
{
    [SerializeField] private BaseWeapon _weaponPrefab; 

    public override void OnPick(GameObject picker)
    {
        WeaponHolder holder = picker.GetComponentInChildren<WeaponHolder>();
        if (holder != null)
        {
            holder.EquipWeapon(_weaponPrefab);
        }
        else
        {
            Debug.LogError("WeaponPickup: WeaponHolder not found on player!");
        }
    }
}
