using UnityEngine;
using UnityEngine.UI;

public class PlaneLogic : MonoBehaviour
{
    private float lifeValue;
    private float t;
    private float lifeScale;

    private Transform planeIconTransform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        planeIconTransform = GetComponentInChildren<Image>().transform;
        print(planeIconTransform.name);
        
        LifeLength();
    }
    

    void LifeLength()
    {
        lifeValue = Random.Range(5, 10);
        Invoke("PlaneLanding", lifeValue);
        
    }
    
    void PlaneLanding()
    {
        Destroy(this.gameObject);
    }
    

    void Update()
    {
        t += Time.deltaTime / lifeValue;
        lifeScale = Mathf.Lerp(0, 1, t);
        planeIconTransform.localScale = new Vector3(1, lifeScale, 1);
    }
    
}
