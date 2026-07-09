using UnityEngine;

public class Dragon : Enemy<DragonParameters>
{
    private float _damage;
    private float _health;
    private float _angerAmount;

    private void Start()
    {
        Debug.Log(this);
        Debug.Log(_damage);
        Debug.Log(_health);
        Debug.Log(_angerAmount);
    }

    protected override void OnInitialize()
    {
        _damage = Parameters.Damage;
        _health = Parameters.Health;
        _angerAmount= Parameters.AngerAmount;
    }
}
