using UnityEngine;
using UnityEngine.UI;

public class PlaneLogic : MonoBehaviour
{
    private float lifeValue;
    private float t;
    private float lifeScale;

    private bool isRightSide;
    private bool MenuOpen = false;
    private bool PlaneHolding = false;

    private GameObject button;
    [SerializeField] private GameObject rightButton;
    [SerializeField] private GameObject leftButton;
    
    private Transform planeIconTransform;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        planeIconTransform = GetComponentInChildren<Image>().transform;
        print(planeIconTransform.name);
        CheckSide();
        LifeLength();
    }
    

    void LifeLength()
    {
        lifeValue = Random.Range(5, 10);
        Invoke("PlaneLanding", lifeValue);
        
    }
    
    void PlaneLanding()
    {
        if (!PlaneHolding)
        {
            RunwayManager.instance.LandPlane(isRightSide);
            Destroy(this.gameObject);
        }

    }
    

    void Update()
    {
        t += Time.deltaTime / lifeValue;
        lifeScale = Mathf.Lerp(0, 1, t);
        planeIconTransform.localScale = new Vector3(1, lifeScale, 1);
    }

    public void Menu()
    {
        print("menu goat");
        if (!MenuOpen)
        {
            button.SetActive(true);
            MenuOpen = true;
        }
        else
        {
            button.SetActive(false);
            MenuOpen = false;
        }

        
    }

    public void HoldPlane()
    {
        PlaneHolding = true;
    }

    void CheckSide()
    {
        if (transform.parent.gameObject.name == "L Layout Group")
        {
            isRightSide = false;
            button = rightButton;
        }
        else
        {
            isRightSide = true;
            button = leftButton;
        }
    }
    
    
}
