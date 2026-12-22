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

    [SerializeField] private GameObject planeModelPrefab;
    
    private GameObject planeOnRunway;
    
    private bool isPlaneInQueue = false;
    
    public void LandPlane(bool isRightSide)
    {
        GameObject planeModelInstance = Instantiate(planeModelPrefab, new Vector3(100, 100, 100), Quaternion.identity);

        print(isRightSide);
        
        if (isRightSide)
        {
            planeModelInstance.GetComponent<Animator>().Play("RightLanding");
        }
        else
        {
            planeModelInstance.GetComponent<Animator>().Play("LeftLanding");
        }
        
        if (isPlaneInQueue)
            PlaneCrash(planeModelInstance);

        planeOnRunway = planeModelInstance;
        
        isPlaneInQueue = true;
    }

    public void ParkPlane()
    {
        Destroy(planeOnRunway);
        planeOnRunway = null;
        
        isPlaneInQueue = false;
    }

    private void PlaneCrash(GameObject planeToCrash)
    {
        print("Plane Crashed");
        Destroy(planeToCrash);
        Destroy(planeOnRunway);
        
        planeOnRunway = null;
        isPlaneInQueue = false;
    }
}
