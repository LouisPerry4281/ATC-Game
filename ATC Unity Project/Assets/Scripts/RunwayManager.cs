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
        if (isPlaneInQueue)
            PlaneCrash();
        
        GameObject planeModelInstance = Instantiate(planeModelPrefab, new Vector3(100, 100, 100), Quaternion.identity);

        print(isRightSide);
        
        if (isRightSide)
        {
            planeModelInstance.GetComponent<Animator>().Play("RightLanding");
            print("isRight");
        }
        else
        {
            planeModelInstance.GetComponent<Animator>().Play("LeftLanding");
            print("isLeft");
        }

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
