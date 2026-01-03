using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyManager : MonoBehaviour
{
    [SerializeField] private List<Enemy> _enemies;
    [SerializeField] private GameObject[] _enemiesArr;
    [SerializeField] private Transform[] _spawnpos;
    [SerializeField] private float _spawnTimer;
    [SerializeField] private int _maxEnemies;


    public List<Enemy> Enemies { get => _enemies; private set => _enemies = value; }

    public void AddEnemy(Enemy enemy)
    {
        _enemies.Add(enemy);
    }

    public void RemoveEnemy(Enemy enemy)
    {
        _enemies.Remove(enemy);
    }

}

