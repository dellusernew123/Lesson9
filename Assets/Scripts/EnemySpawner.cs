using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class EnemySpawner
{
    [SerializeField] private int _enemyAmount = 3;
    public void CreateEnemy<TParameter>(Enemy<TParameter> enemyPrefab, List<TParameter> enemyParameters) where TParameter : EnemyParameters
    {
        for (int i = 0; i < _enemyAmount; i++)
        {
            var enemy = Object.Instantiate(enemyPrefab);
            enemy.Initialize(enemyParameters[Random.Range(0, enemyParameters.Count)]);
        }
    }
}
