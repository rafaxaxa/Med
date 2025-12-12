using System.Diagnostics;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;



public class EnterHospital : MonoBehaviour
{
    
    private Transform pl;
    private Transform Ho;
    public float distance_door = 20f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           

            if (Input.GetKeyDown(KeyCode.E))
            {
                
                SceneManager.LoadScene("Hospital");
            }
        }
    }
}
