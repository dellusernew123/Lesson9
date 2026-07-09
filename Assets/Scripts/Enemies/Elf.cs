using UnityEngine;

public class Elf : Enemy<ElfParameters>
{
    private float _speed;
    private float _dexterity;
    private float _intellect;

    private void Start()
    {
        Debug.Log(this);
        Debug.Log(_speed);
        Debug.Log(_dexterity);
        Debug.Log(_intellect);
    }

    protected override void OnInitialize()
    {
        _speed = Parameters.Speed;
        _dexterity = Parameters.Dexterity;
        _intellect = Parameters.Intellect;
    }
}
