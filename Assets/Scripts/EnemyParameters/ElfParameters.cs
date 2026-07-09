using UnityEngine;
using System;

[Serializable]
public class ElfParameters : EnemyParameters
{
    [field: SerializeField] public float Speed {get; private set;}
    [field: SerializeField] public float Dexterity {get; private set;}
    [field: SerializeField] public float Intellect {get; private set;}
}