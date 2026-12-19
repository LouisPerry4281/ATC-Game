using UnityEngine;

public class PlaneLogic : MonoBehaviour
{
    private float lifeValue;
    private float t;
    private float lifeScale;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LifeLength();
    }
    

    void LifeLength()
    {
        lifeValue = Random.Range(13, 26);
        Invoke("PlaneLanding", lifeValue);
        
    }
    
    void PlaneLanding()
    {
        print("plane landing");
        Destroy(this.gameObject);
    }
    

    void Update()
    {
        t += Time.deltaTime / lifeValue;
        lifeScale = Mathf.Lerp(1, 0, t);
        gameObject.transform.localScale = new Vector3(1, lifeScale, 1);
    }
    
}
