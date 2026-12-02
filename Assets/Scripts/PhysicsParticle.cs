
using UnityEngine;

public class PhysicsParticle : MonoBehaviour
{
    public float mass;
    public float Radius => transform.localScale.x * 0.5f;
    public Vector3 initialVel;

    Vector3 initialPos;

    public Vector3 acc;
    public Vector3 vel;
    public Vector3 pos;

    void Awake()
    {
        initialPos = transform.position;
        pos = initialPos;
    }

    public void MoveSemiImplicitEuler(SimulatorVariables _sv)
    {
        Vector3 netForce = CalculateNetForce(_sv);
        acc = CalculateAcceleration(netForce);
        vel += acc * Time.fixedDeltaTime;
        pos += vel * Time.fixedDeltaTime;
    }

    Vector3 CalculateNetForce(SimulatorVariables _sv)
    {
        Vector3 netForce = Vector3.zero;
        netForce += CalculateGravitationalForce(_sv.gravity);
        netForce += CalculateDragForce(_sv.airFlow, _sv.dragCoef);

        return netForce;
    }

    Vector3 CalculateGravitationalForce(Vector3 _gravity)
    {
        return _gravity * mass;
    }

    Vector3 CalculateDragForce(Vector3 _airFlow, float _dragCoef)
    {
        Vector3 dragDir = (_airFlow - vel).normalized;
        Vector3 drag = dragDir * _dragCoef * (_airFlow - vel).magnitude;
        return drag;
    }

    Vector3 CalculateAcceleration(Vector3 _force)
    {
        return _force / mass;
    }

    public void Throw()
    {
        ResetParticle();
        vel = initialVel;
    }

    public void ResetParticle()
    {
        pos = initialPos;
        transform.position = Vector3.zero;
        vel = Vector3.zero;
        acc = Vector3.zero;

        TransformMove();
    }

    public void TransformMove()
    {
        transform.position = pos;
    }
}
