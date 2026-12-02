using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SphereObstacle : MonoBehaviour
{
    public Vector3 center => transform.position;
    public float radius => transform.localScale.x * 0.5f;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(center, radius);
    }
}
