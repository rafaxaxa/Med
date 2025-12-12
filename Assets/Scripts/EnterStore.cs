using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class EnterStore : MonoBehaviour
{
 
    private Transform pl;
    private Transform pl2;
    private Transform St;
    public float distance_door = 20f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {

        pl = GameObject.FindGameObjectWithTag("Player").transform;
        //pl2 = GameObject.Find("Player2").transform;
        St = GameObject.FindGameObjectWithTag("Butao").transform;

        
    }

    // Update is called once per frame
    void Update()
    {
       /* float dis = Vector3.Distance(pl.position, St.position);
        //float dist = Vector3.Distance(pl2.position, St.position);
        if (dis <= distance_door)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
               
                SceneManager.LoadScene("Store");

            }
          if (dist <= distance_door)
            {
                if (Input.GetKeyDown(KeyCode.E))
                {

                    SceneManager.LoadScene("Store");
                    EntSt++;
                }
            } 
            
        }*/ 
    }
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {


            if (Input.GetKeyDown(KeyCode.E))
            {
                SceneManager.LoadScene("Store");
            }
        }
    }
}
