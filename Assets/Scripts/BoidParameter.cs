using UnityEngine;

[CreateAssetMenu(fileName = "BoidParameter", menuName = "Scriptable Objects/BoidParameter")]
public class BoidParameter : ScriptableObject
{
    [SerializeField]
    [Range(0, 10)]
    private float maxSpeed = 1f;

    [SerializeField]
    [Range(.1f, .5f)]
    private float maxForce = .03f;

    [SerializeField]
    [Range(1, 10)]
    private float neighborhoodRadius = 3f;

    [SerializeField]
    [Range(0.1f, 10f)]
    private float separationRadius = 1f;

    [SerializeField]
    [Range(0, 3)]
    private float separationAmount = 1f;

    [SerializeField]
    [Range(0, 3)]
    private float cohesionAmount = 1f;

    [SerializeField]
    [Range(0, 3)]
    private float alignmentAmount = 1f;

    public float MaxSpeed{ get { return maxSpeed; } }
    public float MaxForce { get { return maxForce; } }    
    public float NeighborhoodRadius { get { return neighborhoodRadius; } }
    public float SeparationRadius { get {return separationRadius; } }
    public float SeparationAmount { get { return separationAmount; } }
    public float CohesionAmount { get { return cohesionAmount; } }
    public float AlignmentAmount { get {return alignmentAmount; } }

}
