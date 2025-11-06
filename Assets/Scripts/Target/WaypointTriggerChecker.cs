using System;
using UnityEngine;

public class WaypointTriggerChecker : MonoBehaviour
{
    public event Action Triggered;

    private void OnTriggerEnter(Collider collider)
    {
        if (collider.gameObject.TryGetComponent(out Waypoint waypoint))
            Triggered?.Invoke();
    }
}