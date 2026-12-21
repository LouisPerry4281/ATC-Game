using System;
using UnityEngine;

public class RunwayManager : MonoBehaviour
{
    public static RunwayManager instance;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private bool isPlaneInQueue = false;
    
    public void LandPlane()
    {
        
    }

    private void ParkPlane()
    {
        
    }
    
    
}
