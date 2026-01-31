using Unity.Mathematics;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;

public class plater_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Vector2 dir;
    public float spe;
    public FullScreenPassRendererFeature ren;
    public Material mat1;
    public Material mat2;
    public float now;
    public Animator animator;
    public bool can_move;
    public bool can_climb;
    public Rigidbody2D rb;
    public Vector2 up_down;
    public bool can_attack;
    public bool attacking;

    public GameObject attack_box_object;

    public trans_script trans;
    public enum PROPERTY
    {
        floor,
        in_ladder,
        jump,
        climb,
        attack,
    }
    PROPERTY cur;
    void Start()
    {
       animator = GetComponent<Animator>();
        rb= GetComponent<Rigidbody2D>();
        cur = PROPERTY.floor;

        
    }

    // Update is called once per frame
    void Update()
    {

        if (cur == PROPERTY.floor)
        {
            if (dir.x > 0)
            {
                transform.localScale = new Vector3(1, 1, 1);
                animator.Play("walk");
            }
            else if (dir.x < 0)
            {
                transform.localScale = new Vector3(-1, 1, 1);
                animator.Play("walk");
            }
            else if (dir.x == 0)
            {
                animator.Play("New Animation");
            }
        }

        if (cur==PROPERTY.climb) {
            animator.Play("climb");
        }
        if (cur == PROPERTY.attack) { 
            AnimatorStateInfo info= animator.GetCurrentAnimatorStateInfo(0);

            if (info.normalizedTime > 0.9) {
                attacking = false;
                cur = PROPERTY.floor;
                attack_box_object.SetActive(false);
            }

        }

        transform.position=transform.position+new Vector3(dir.x,0,0)* Time.deltaTime*spe;
        transform.position = transform.position + new Vector3(0, up_down.x, 0) * Time.deltaTime * spe;
    }
    public void stop_move() {
        can_move=false;
     can_climb=false;
        }
    public void start_move()
    {
        can_move = true;
        can_climb = false;
    }
    public void on_move(InputAction.CallbackContext ctx) {

        if (can_move)
        {
            if (ctx.phase == InputActionPhase.Performed)
            {

                Vector2 tmp = ctx.ReadValue<Vector2>();
                dir = tmp;
            }
            if (ctx.phase == InputActionPhase.Canceled) {
                dir = Vector2.zero;
            }
        }
    
    }

    public void on_attack(InputAction.CallbackContext ctx)
    {
        if (can_attack&&!attacking)
        {
            if (ctx.phase == InputActionPhase.Performed)
            {
                
                attacking= true;
                animator.Play("attack");
                cur = PROPERTY.attack;
                attack_box_object.SetActive(true);
  
            }
            if (ctx.phase == InputActionPhase.Canceled)
            {
                dir = Vector2.zero;
            }
        }

    }

    public void on_climb(InputAction.CallbackContext ctx)
    {

        if (can_climb)
        {
            if (ctx.phase == InputActionPhase.Performed)
            {

                rb.gravityScale = 0;
                float val=ctx.ReadValue<float>();
                up_down.x = val;
                cur = PROPERTY.climb;
            }
            if (ctx.phase == InputActionPhase.Canceled) {
                up_down.x = 0;

            }

        }

    }
    public void on_change(InputAction.CallbackContext ctx) {

            if (ctx.phase == InputActionPhase.Performed&&cur==PROPERTY.floor||cur==PROPERTY.in_ladder)
            {
            trans.on_trnas();
            }
        

    }

    private void OnTriggerStay2D(Collider2D other)
    {
        if (other.name.Contains("ladder")) {
            can_climb = true;
       
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.name.Contains("ladder")) {
            can_climb = false;
            rb.gravityScale = 1;
            cur = PROPERTY.floor;
        }   
    }
}
