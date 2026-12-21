
using UnityEngine;

[CreateAssetMenu(fileName = "PhysicsConstants", menuName = "Physics/Constants")]
public class PhysicsConstantsSO : ScriptableObject
{
    [Header("Константы")]
    public float gravity = 9.81f;
}
