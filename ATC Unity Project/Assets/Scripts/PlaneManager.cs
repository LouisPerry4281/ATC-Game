using System;
using UnityEngine;
using System;
using System.Collections;
using Random = UnityEngine.Random;

public class PlaneManager : MonoBehaviour
{
    public static PlaneManager instance;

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
    
    //Ref planeData

    [SerializeField] private Transform uiCanvas;
    [SerializeField] private Transform l_LayoutGroup, r_LayoutGroup;
    
    [SerializeField] private GameObject planePrefab;

    [SerializeField] private float xSpawnPoint, ySpawnPoint;

    private void SpawnPlane()
    {
        Vector2 spawnPoint = GenerateRandomSpawnPoint();
        
        GameObject planeInstance = Instantiate(planePrefab, Vector3.zero, Quaternion.identity,  uiCanvas);
        //planeInstance.transform.localPosition = spawnPoint;
        
        if (spawnPoint.x > 0)
            planeInstance.transform.SetParent(r_LayoutGroup);
        else
            planeInstance.transform.SetParent(l_LayoutGroup);
    }

    private Vector2 GenerateRandomSpawnPoint()
    {
        Vector2 spawnPoint = Vector2.zero;
        
        float randomYValue = Random.Range(-ySpawnPoint, ySpawnPoint);
        int xSide = Random.Range(0, 2);

        if (xSide == 1)
            spawnPoint.x = xSpawnPoint;
        else
            spawnPoint.x = -xSpawnPoint;
        
        spawnPoint = new Vector2(spawnPoint.x, randomYValue);
        return spawnPoint;
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            SpawnPlane();
        }
    }
}
