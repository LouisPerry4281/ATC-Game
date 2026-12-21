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

    private GameObject planeOnRunway;
    
    private bool isPlaneInQueue = false;
    
    public void LandPlane(bool isRightSide)
    {
        if (isPlaneInQueue)
            PlaneCrash();

        isPlaneInQueue = true;
    }

    public void ParkPlane()
    {
        planeOnRunway = null;
        
        isPlaneInQueue = false;
    }

    private void PlaneCrash()
    {
        Destroy(planeOnRunway);
    }
}
