
using System;
using UnityEngine;

public enum FormulaCalculationType
{
    GravityForce,       // m * g
    PotentialEnergy,    // m * g * h
    KineticEnergy,      // m * v^2 / 2
    Pressure,           // F / S
    Density             // m / V
}

[Serializable]
public class FormulaEntry
{
    public string title = "Новая формула";
    [TextArea(1, 3)]
    public string displayText = "F = ...";
    public FormulaCalculationType calculationType;
    public string[] inputDescriptions = new string[] { "Значение" };
}
