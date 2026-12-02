using UnityEngine;

public class SegmentObstacle : MonoBehaviour
{
    public Vector3 A => transform.position - transform.right * transform.localScale.x * 0.5f;
    public Vector3 B => transform.position + transform.right * transform.localScale.x * 0.5f;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(A, B);
    }
}
