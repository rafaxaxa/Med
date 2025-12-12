using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class ExitStore : MonoBehaviour
{
    public GameObject NeverDelet;
    public GameObject gangster;
    private float dist = 17f;
    private Transform pl;
    private Transform Door;

    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        pl = GameObject.FindGameObjectWithTag("PlayerSt").transform;
        Door = GameObject.FindGameObjectWithTag("DoorStoreE").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float dis = Vector3.Distance(pl.position, Door.position);
        

        if (dis < dist)
        {
            
            if (Input.GetKeyDown(KeyCode.E))
            {

                SceneManager.LoadScene("SampleScene");
 
            }
        }
    }




}
