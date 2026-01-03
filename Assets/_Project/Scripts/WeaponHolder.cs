using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponHolder : MonoBehaviour
{
    private Weapon _equippedWeapon;
    private PlayerController _player;

    private void Awake()
    {
        _player = GetComponent<PlayerController>();
    }

    public void EquipWeapon(Weapon weaponPrefab)
    {
        if (_equippedWeapon != null)
            Destroy(_equippedWeapon.gameObject);

        _equippedWeapon = Instantiate(weaponPrefab, transform);

        if (_equippedWeapon is BaseWeapon bw)
        {
            bw.Equip(_player);
        }
    }
}