using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStat : Stat
{
    [SerializeField]
    string _name;

    public string Name { get { return _name; } set { _name = value; } }
}
