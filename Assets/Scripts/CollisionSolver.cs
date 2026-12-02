using UnityEngine;

public static class CollisionSolver
{
    public static void ParticleVSPlaneObstacle(PhysicsParticle _particle, PlaneObstacle _plane, SimulatorVariables _sv)
    {
        // Get the dot product which is the general distance to the center of the particle from the plane
        float d = Vector3.Dot(_particle.pos - _plane.point, _plane.normal);

        // If general distance is not colliding with the particle radius, return
        if (d > _particle.Radius) return;

        // Get the exact distance from the particles edge to the plane
        float s = _particle.Radius - d;
        
        // Ensure collision aim is the same direction the plane is facing
        _particle.pos += s * _plane.normal;

        // Multiply velocity with direction of plane to check if particle is moving towards collider
        float vn = Vector3.Dot(_particle.vel, _plane.normal);
        
        // Remove velocity
        if (vn < 0f)
        {
            _particle.vel -= (1f + _sv.coefRestitution) * vn * _plane.normal;
        }
    }

    public static void ParticleVSSphereObstacle(PhysicsParticle _particle, SphereObstacle _sphere, SimulatorVariables _sv)
    {
        // Get the distance
        float d = Mathf.Abs(Vector3.Distance(_particle.pos, _sphere.center));
        
        // If colliders do not overlap, return
        if (d > _particle.Radius + _sphere.radius) return;
        
        // Get the normal and ensure no division by zero
        Vector3 n = (_particle.pos - _sphere.center) / (Mathf.Abs(Vector3.Distance(_particle.pos, _sphere.center)) + 1e-6f);
        
        // Get velocity based normal
        Vector3 v = Vector3.Scale(_particle.vel, n);
        
        // Penetration depth
        float s = (_particle.Radius + _sphere.radius) - d;
        
        // Push collider out
        _particle.pos += (s * v);

        // Figure out if object is moving towards collider
        float vn = Vector3.Dot(_particle.vel, n);
        
        if (vn < 0f)
        {
            // Apply velocity change
            _particle.vel -= (1f + _sv.coefRestitution) * vn * n;
        }
    }

    public static void ParticleVSSegmentObstacle(PhysicsParticle _particle, SegmentObstacle _segment, SimulatorVariables _sv)
    {
        // Get the distances
        Vector3 l = _segment.B - _segment.A;
        Vector3 h = _particle.pos - _segment.A;
        float t = Mathf.Clamp01((Vector3.Dot(h, l)) / (Vector3.Dot(l, l)));
        
        // Get the point along the segment that is closest to the particle
        Vector3 c = _segment.A + (t * l);
        float d = Mathf.Abs(Vector3.Distance(_particle.pos, c));
        
        // Get the normal and ensure no division by zero
        Vector3 n = (_particle.pos - c) / (d + 1e-6f);
        
        // If colliders do not overlap, return
        if (d > _particle.Radius) return;
        
        float s  = _particle.Radius - d;
        
        _particle.pos += s * n;
        
        float vn = Vector3.Dot(_particle.vel, n);

        if (vn < 0f)
        {
            _particle.vel -= (1f + _sv.coefRestitution) * vn * n;
        }
    }

    public static void ParticleVSParticle(PhysicsParticle _p1, PhysicsParticle _p2, SimulatorVariables _sv)
    {
        // Get the distance
        float d = Vector3.Distance(_p1.pos, _p2.pos);
        
        // If colliders do not overlap, return
        if (d > _p1.Radius + _p2.Radius) return;

        // Get the normal and ensure no division by zero
        Vector3 n = (_p1.pos - _p2.pos) / (d + 1e-6f);

        // Penetration depth
        float s = (_p1.Radius + _p2.Radius) - d;

        // Inverse-mass weights
        float invM1 = 1f / Mathf.Max(_p1.mass, 1e-6f);
        float invM2 = 1f / Mathf.Max(_p2.mass, 1e-6f);
        float invMassSum = invM1 + invM2;

        // Position correction split by inverse mass
        _p1.pos += s * n * (invM1 / invMassSum);
        _p2.pos -= s * n * (invM2 / invMassSum);
        
        float vn = Vector3.Dot(_p1.vel - _p2.vel, n);

        if (vn < 0f)
        {
            // Impulse scaled so the lighter particle gets the larger velocity change
            float impulseMag = (1f + _sv.coefRestitution) * vn / invMassSum;
            Vector3 impulse = impulseMag * n;

            _p1.vel -= impulse * invM1;
            _p2.vel += impulse * invM2;
        }
    }
}