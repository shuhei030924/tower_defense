using UnityEngine;

public class Waypoint : MonoBehaviour
{
    // Simple waypoint marker
    void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, 0.3f);
    }
}
