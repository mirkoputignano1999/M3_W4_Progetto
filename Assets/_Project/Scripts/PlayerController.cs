using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : Creature
{

    private float _horizontal;
    private float _vertical;
    public float _lastDir = 1f;

    public bool IsDead { get => _isDead; }

    public Vector2 Direction { get; private set; }


    private void Update()
    {
        _horizontal = Input.GetAxisRaw("Horizontal");
        _vertical = Input.GetAxisRaw("Vertical");

        Direction = new Vector2(_horizontal, _vertical);
        _mover2D.SetAndNormalizeInput(Direction);


        _animHandler.SetHorizontalSpeed(_horizontal);
        if (_horizontal != 0)
        {
            _lastDir = Mathf.Sign(_horizontal);
            _animHandler.SetLastDirection(_lastDir);
        }
    }


    public override void Hit(int damage)
    {
        if (_isDead) return;

        base.Hit(damage);
        //_shakeOnHit.ShakeOnHit();
    }

    public override void Die()
    {
        base.Die();
    }

}