using UnityEngine;
using System;

[Serializable]
public class OrkParameters : EnemyParameters
{
    [field: SerializeField] public float Strength {get; private set;}
    [field: SerializeField] public float Size {get; private set;}
    [field: SerializeField] public float Weight {get; private set;}
}