using DG.Tweening;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;

public class trans_script : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public Material mat;
    public bool can_trans;
    public float num;
    public float ti;
    public GameObject pl;
    public float spe;
    public plater_script plater_sc;
    public plant_script plant_sc;


    public GameObject back1, back2;
    public string cur_world;

    

    public enum PROPERTY
    {
        NONE,
        start_fade_in,
        start_fade_out,
       
    }
    public PROPERTY cur_state;
    void Start()
    {
        can_trans = true;
        //plat_sc = pl.GetComponent<plater_script>();
        
    }

    // Update is called once per frame
    void Update()
    {
        if (cur_state == PROPERTY.start_fade_in) {
            num -= Time.deltaTime * spe;
            if (num <= 0) {
                num = 0;
            }

            if (num == 0) {
                if (cur_world == "world1")
                {
                    back1.SetActive(false);
                    back2.SetActive(true);
         
                }
                else {
                    back1.SetActive(true);
                    back2.SetActive(false);
                }
                string plant_state = plant_sc.check_state();
                if (plant_state == "on_fire")
                {
                    plant_sc.set_dead();
                }
                cur_state = PROPERTY.start_fade_out;
            }
        }
        if (cur_state == PROPERTY.start_fade_out) { 
        num+= Time.deltaTime * spe;
            if (num >= 1.5) {
                num = 1.5f;
                if (cur_world == "world1")
                {
                    cur_world = "world2";
                }
                else if (cur_world == "world2") {
                    cur_world = "world1";
                }
                cur_state = PROPERTY.NONE;

                plater_sc.start_move();



                can_trans = true;

            }
        }


        mat.SetFloat("_Float", num);
    }

    public void on_trnas() {
        if (can_trans)
        {
            can_trans = false;
            plater_sc.stop_move();

            if (cur_state == PROPERTY.NONE)
            {
                cur_state = PROPERTY.start_fade_in;
            }
        }

    }


}
