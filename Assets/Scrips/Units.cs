using System;
using UnityEngine;

[Serializable]
public class Unit
{
    public int level;
    public int hp;
    public GameObject unitPrefab;

    public Unit(int _level, int _hp, GameObject _unitPrefab)
    {
        level = _level;
        hp = _hp;
        unitPrefab = _unitPrefab;
    }
}
