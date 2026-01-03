using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : Creature
{
    [SerializeField] protected Weapon _weapon;
    [SerializeField] protected List<Pickup> _pickupWeapons;
    [SerializeField] protected float _speed;
    [SerializeField] protected int _damage;

    //protected EnemyManager _enemyManager;
    protected bool _playerInTrigger;
    protected bool _instantiateWeapon = true;


    protected override void Awake()
    {
        base.Awake();
       // _enemyManager = FindObjectOfType<EnemyManager>();
        //_enemyManager.AddEnemy(this);
    }

    protected virtual void EnemyMovement()
    {

    }

  

    public override void Die()
    {
        base.Die();
       // _enemyManager.RemoveEnemy(this);
    }


    private void FixedUpdate()
    {
        if (_playerInTrigger)
        {
            EnemyMovement();
        }
    }

    protected virtual void OnCollisionEnter2D(Collision2D collision)
    {
        var lifeController = collision.collider.GetComponent<LifeController>();

        if (collision.collider.TryGetComponent<PlayerController>(out var player))
        {
            player.Hit(_damage);

            if (lifeController.Hp <= 0)
            {
                player.Die();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<PlayerController>(out var player))
        {
            if (player != null)
            {
                _playerInTrigger = true;
            }

        }

    }
}
