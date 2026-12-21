
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FormulasDatabase", menuName = "Physics/Formulas Database")]
public class FormulasDatabaseSO : ScriptableObject
{
    public List<FormulaEntry> formulas = new List<FormulaEntry>();
}
