using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Miss_sery : MonoBehaviour
{
    public AudioSource seryng, missCompletesound2;
    public GameObject sery;
    public bool missionFormissons;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        missionFormissons = false;
        seryng.Stop();
        missCompletesound2.Stop();
    }

    // Update is called once per frame
    void Update()
    {

    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {

            if (sery != null)
            {

                if (Input.GetKeyDown(KeyCode.E) && sery.activeSelf == true && seryng != null)
                {
                    seryng.Play();
                    Destroy(sery.gameObject);
                    StartCoroutine(Sery());
                    missionFormissons = true;

                }
            }
        }
    }
    IEnumerator Sery()
    {
        yield return new WaitForSeconds(2f);
        Debug.Log("2seg");
        missCompletesound2.Play();

    }
}
