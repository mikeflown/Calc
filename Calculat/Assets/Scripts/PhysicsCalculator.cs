
using UnityEngine;

public static class PhysicsCalculator
{
    private static PhysicsConstantsSO _constants;
    public static PhysicsConstantsSO Constants
    {
        get
        {
            if (_constants == null)
                _constants = Resources.Load<PhysicsConstantsSO>("PhysicsConstants");
            return _constants;
        }
    }
    public static float Calculate(FormulaCalculationType type, float[] values)
    {
        if (values == null || values.Length == 0) return 0f;
        float g = Constants != null ? Constants.gravity : 9.81f;

        switch (type)
        {
            case FormulaCalculationType.GravityForce:
                return values[0] * g;
            case FormulaCalculationType.PotentialEnergy:
                return values.Length > 1 ? values[0] * g * values[1] : 0f;
            case FormulaCalculationType.KineticEnergy:
                return values.Length > 1 ? (values[0] * values[1] * values[1]) / 2f : 0f;
            case FormulaCalculationType.Pressure:
                return values.Length > 1 && values[1] != 0f ? values[0] / values[1] : 0f;
            case FormulaCalculationType.Density:
                return values.Length > 1 && values[1] != 0f ? values[0] / values[1] : 0f;
            default:
                return 0f;
        }
    }
}
