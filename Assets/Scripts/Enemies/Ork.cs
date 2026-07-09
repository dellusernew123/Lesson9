using UnityEngine;

public class Ork : Enemy<OrkParameters>
{
    private float _strength;
    private float _size;
    private float _weight;

    private void Start()
    {
        Debug.Log(this);
        Debug.Log(_strength);
        Debug.Log(_size);
        Debug.Log(_weight);
    }

    protected override void OnInitialize()
    {
            _strength = Parameters.Strength;
            _size = Parameters.Size;
            _weight= Parameters.Weight;
    }
}
