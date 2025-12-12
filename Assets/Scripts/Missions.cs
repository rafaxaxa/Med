using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Missions : MonoBehaviour
{
    public AudioSource missioncComp, missioncComp2;
    public GameObject M1,M2;
    public bool m1,m2;

    public bool tocou;
    public MedicationBox medication;
    public Miss_sery miss_Sery;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        M1.SetActive(false);
        M2.SetActive(false);
        m1 = false;
        m2=false;
        missioncComp.Stop();
    }

    // Update is called once per frame
    void Update()
    {
        if (M1 != null)
        {
            if (Input.GetKeyDown(KeyCode.M) && m1 == false)
            {
                M1.SetActive(true);
                m1 = true;
            }
            else if (Input.GetKeyDown(KeyCode.M) && m1 == true)
            {
                M1.SetActive(false);
                m1 = false;


            }

            if (medication.deu)
            {
                missioncComp.Play();
                Destroy(M1);
            }
        }

        if (medication.deu==true && M2 != null)
        {
            if (Input.GetKeyDown(KeyCode.M) && m2 == false)
            {
                M2.SetActive(true);
                m2 = true;
            }
            else if (Input.GetKeyDown(KeyCode.M) && m2 == true)
            {
                
                M2.SetActive(false);
                m2 = false;
                

            }
            

        }
        if (miss_Sery.missionFormissons)
        {
            M2.SetActive(false);
        }

    }
    

}
