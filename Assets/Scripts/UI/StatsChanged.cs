using System;
using UnityEngine;

public enum StatType
{
    CurrentAmmo,
    MaxAmmo,
    Grenades,
    Health
}

public readonly struct StatChanged
{
    public readonly int Current;
    public readonly int Grenades;
    public readonly int Max;

    public StatChanged(int current, int grenades, int max)
    {
        Current = current;
        Max = max;
        Grenades = grenades;
    }
}
