using System;
using UnityEngine;

public class Simulator : MonoBehaviour
{
    public SimulatorVariables simulatorVariables;

    PhysicsParticle[] particles;
    PlaneObstacle[] planes;
    SphereObstacle[] spheres;
    SegmentObstacle[] lineSegments;

    public GameObject particlePrefab;
    [Range(1f, 100)]
    public int numberOfParticles;
    public Vector2 x_Range;
    public Vector2 y_Range;

    bool isRunning;

    void Start()
    {
        InstantiateParticles();
        planes = FindObjectsByType<PlaneObstacle>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        spheres = FindObjectsByType<SphereObstacle>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
        lineSegments = FindObjectsByType<SegmentObstacle>(FindObjectsInactive.Exclude, FindObjectsSortMode.None);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isRunning) ResetAll();
            else ThrowAll();
        }
    }

    void FixedUpdate()
    {
        if (!isRunning) return;

        foreach (PhysicsParticle p in particles)
        {
            // For every type of physics step, check to see if any particles have collided and update their motion
            p.MoveSemiImplicitEuler(simulatorVariables);
            foreach (PlaneObstacle plane in planes)
            {
                CollisionSolver.ParticleVSPlaneObstacle(p, plane, simulatorVariables);
            }
            foreach (SphereObstacle sphere in spheres)
            {
                CollisionSolver.ParticleVSSphereObstacle(p, sphere, simulatorVariables);
            }
            foreach (SegmentObstacle line in lineSegments)
            {
                CollisionSolver.ParticleVSSegmentObstacle(p, line, simulatorVariables);
            }
            foreach (PhysicsParticle p2 in particles)
            {
                // Skip physics check with the particle itself
                if (p.Equals(p2)) continue;
                CollisionSolver.ParticleVSParticle(p, p2, simulatorVariables);
            }
        }
        
        foreach (PhysicsParticle p in particles)  p.TransformMove();
    }
    void InstantiateParticles()
    {
        particles = new PhysicsParticle[numberOfParticles];
        for (int i = 0; i < numberOfParticles; i++)
        {
            GameObject go = Instantiate(particlePrefab, new Vector3(UnityEngine.Random.Range(x_Range.x, x_Range.y), UnityEngine.Random.Range(y_Range.x, y_Range.y), 0.0f), Quaternion.identity, transform);
            particles[i] = go.GetComponent<PhysicsParticle>();
        }
    }
    void ThrowAll()
    {
        foreach (PhysicsParticle p in particles) p.Throw();
        isRunning = true;
    }

    void ResetAll()
    {
        isRunning = false;
        foreach (PhysicsParticle p in particles) p.ResetParticle();
    }
}

[Serializable]
public class SimulatorVariables
{
    public Vector3 gravity = new Vector3(0f, -9.81f, 0f);
    public Vector3 airFlow = Vector3.zero;
    public float dragCoef = 1.7f;
    [Range(0f, 1f)]
    public float coefRestitution = 0.5f;
    public float bounceThreshold = 4.0f;
}
