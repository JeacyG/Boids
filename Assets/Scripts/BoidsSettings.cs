using UnityEngine;

[CreateAssetMenu(fileName = "BoidsSettings", menuName = "Boids/BoidsSettings")]
public class BoidsSettings : ScriptableObject
{
    [Header("Movement")]
    public float minSpeed = 2f;
    public float maxSpeed = 5f;
    public float turnFactor = 4f;
    public float randomness = 0.02f;
    public float smoothFactor = 4f;
    
    [Header("Behavior Radii")]
    public float perceptionRadius = 5f;
    public float separationRadius = 1f;
    
    [Header("Weights")]
    public float alignmentWeight = 1f;
    public float cohesionWeight = 1f;
    public float separationWeight = 1f;
}
