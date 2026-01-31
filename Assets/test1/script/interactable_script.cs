using UnityEngine;

public class interactable_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public enable_disable_script enable_disable_sc;
    public plant_script plant_sc;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.name.Contains("attack")) {

            if (gameObject.name.Contains("crack")) {
                plant_sc.set_on_fire();
                enable_disable_sc.on_crack_fin();
                
            }




        }
    }

}
