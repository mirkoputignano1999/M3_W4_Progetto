using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyFollower : Enemy
{
    private PlayerController _player;

    protected override void Awake()
    {
        base.Awake();
        _player = FindObjectOfType<PlayerController>();
    }

    protected override void EnemyMovement()
{
    if (_player == null || _isDead) return;

    Vector2 currentPos = transform.position;
    Vector2 targetPos = _player.transform.position;

    Vector2 newPos = Vector2.MoveTowards(
        currentPos,
        targetPos,
        _speed * Time.fixedDeltaTime
    );

    transform.position = newPos;

    Vector2 dir = (targetPos - currentPos).normalized;

    //_animHandler.SetDirectionalSpeed(dir);
    //_animHandler.SetIsMoving(true);
}

    protected override void OnCollisionEnter2D(Collision2D collision)
{
    if (_isDead) return;

    if (collision.collider.TryGetComponent<PlayerController>(out var player))
    {
        player.Hit(_damage);
        Die();
    }
}
}