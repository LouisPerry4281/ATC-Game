using UnityEngine;

public class ParkTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == LayerMask.NameToLayer("Plane"))
        {
            RunwayManager.instance.ParkPlane();
        }
    }
}
