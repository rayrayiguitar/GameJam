using UnityEngine;

public class enable_disable_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject crack_object;
    public GameObject spot_light_object;
    public GameObject hole_object;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void on_crack_fin() { 
    crack_object.SetActive(false);
    hole_object.SetActive(true);
    spot_light_object.SetActive(true);
    }

}
