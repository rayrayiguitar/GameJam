using UnityEngine;

public class plant_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

     public enum PROPERTY
    {
        alive,
        on_fire,
        dead
    }
    public Animator animator;
    public bool has_change_world;
    PROPERTY cur;

    void Start()
    {
        cur=PROPERTY.alive;
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void set_on_fire() {

        if (cur == PROPERTY.alive)
        {
            cur = PROPERTY.on_fire;
            animator.Play("shock");
        }
    }
    public void set_dead() { 
    cur= PROPERTY.dead;
        animator.Play("dead");
    }
    public string check_state() {
        if (cur == PROPERTY.alive) {
            return "alive";
        }
        if (cur == PROPERTY.on_fire)
        {
            return "on_fire";
        }
        if (cur == PROPERTY.dead)
        {
            return "dead";
        }
        return "";
    }
}
