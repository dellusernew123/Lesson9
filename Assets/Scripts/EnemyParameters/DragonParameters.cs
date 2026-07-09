using UnityEngine;
using System;

[Serializable]
public class DragonParameters : EnemyParameters
{
    [field: SerializeField] public float Damage {get; private set;}
    [field: SerializeField] public float Health {get; private set;}
    [field: SerializeField] public float AngerAmount {get; private set;}
}
