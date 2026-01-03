using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseWeapon : Weapon
{
    private PlayerController _playerController;
    private bool _isEquipped;

    public void Equip(PlayerController player)
    {
        _playerController = player;
        _isEquipped = true;
    }

    protected void Awake()
    {
        _isEquipped = false;
    }

    public override void Fire()
    {
        if (!_isEquipped || _playerController == null || _bulletPrefab == null)
            return;

        float offSet = 0.5f;
        Vector2 shootDir = new Vector2(_playerController._lastDir, 0f);

        Bullet bullet = Instantiate(_bulletPrefab);
        bullet.transform.position =
            (Vector2)_playerController.transform.position + shootDir * offSet;

        bullet.SetUp(shootDir);
    }
}