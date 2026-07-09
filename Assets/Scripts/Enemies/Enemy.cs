using UnityEngine;

public abstract class Enemy<TParameter> : MonoBehaviour where TParameter : EnemyParameters
{
    protected TParameter Parameters;

    public void Initialize(TParameter parameters)
    {
        Parameters = parameters;
        OnInitialize();
    }

    protected abstract void OnInitialize();
}
