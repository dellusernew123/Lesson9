using System.Collections.Generic;
using UnityEngine;

public class EnemyConfigurator : MonoBehaviour
{
    [SerializeField] private EnemySpawner _enemySpawner = new EnemySpawner();

    [SerializeField] private Elf _elf;
    [SerializeField] private Ork _ork;
    [SerializeField] private Dragon _dragon;

    [SerializeField] private List<ElfParameters> _elfParameters = new List<ElfParameters>();
    [SerializeField] private List<OrkParameters> _orkParameters = new List<OrkParameters>();
    [SerializeField] private List<DragonParameters> _dragonParameters = new List<DragonParameters>();

    private void Awake()
    {
        _enemySpawner.CreateEnemy(_elf, _elfParameters);
        _enemySpawner.CreateEnemy(_ork, _orkParameters);
        _enemySpawner.CreateEnemy(_dragon, _dragonParameters);
    }
}
