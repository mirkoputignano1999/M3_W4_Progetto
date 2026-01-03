using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] protected int _damage = 1;
    [SerializeField] protected float _speed = 10f;
    [SerializeField] protected float _lifeSpan = 2f;

    private Rigidbody2D _rb;

    protected void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
    }

    protected void Start()
    {
        Destroy(gameObject, _lifeSpan);
    }

    public void SetUp(Vector2 direction)
    {
        direction = direction.normalized;

        _rb.velocity = direction * _speed;
        transform.up = direction;
    }


   private void OnTriggerEnter2D(Collider2D collision)
{
    if (collision.GetComponentInParent<Enemy>() is Enemy enemy)
    {
        enemy.Hit(_damage);
        Destroy(gameObject);
    }
}
}

