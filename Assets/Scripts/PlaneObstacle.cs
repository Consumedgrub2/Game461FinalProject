using UnityEngine;

public class PlaneObstacle : MonoBehaviour
{
    public Vector3 point => transform.position;
    public Vector3 normal => transform.up;

    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawRay(point, normal);
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(point - transform.right * 100.0f, point + transform.right * 100.0f);
    }
}
