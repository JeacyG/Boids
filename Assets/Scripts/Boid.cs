using UnityEngine;

public class Boid : MonoBehaviour
{
    [HideInInspector] public Vector3 velocity = Vector3.zero;
    [SerializeField] public Animator animator;
}
