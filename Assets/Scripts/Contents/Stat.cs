using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Stat : MonoBehaviour
{
    [SerializeField]
    protected float _moveSpeed;
    [SerializeField]
    protected int _typeA;
    [SerializeField]
    protected int _typeB;
    [SerializeField]
    protected int _typeC;
    [SerializeField]
    protected int _typeD;

    public float MoveSpeed { get { return _moveSpeed; } set { _moveSpeed = value;  } }
    public int TypeA { get { return _typeA; } set { _typeA = value; } }
    public int TypeB { get { return _typeB; } set { _typeB = value; } }
    public int TypeC { get { return _typeC; } set { _typeC = value; } }
    public int TypeD { get { return _typeD; } set { _typeD = value; } }

    private void Start()
    {
        _moveSpeed = 5.0f;
        _typeA = 0;
        _typeB = 0;
        _typeC = 0;
        _typeD = 0;

    }
}
