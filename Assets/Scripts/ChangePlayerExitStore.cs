using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class ChangePlayerExitStore : MonoBehaviour
{
    public NeverDelete neverDelete;
    public GameObject Player2;
    public GameObject Player;
    public GameObject NeverDel;
    public float num = 0;
    public static bool created = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        



    }
    void Start()

    {   
        if (!created)
        {
            DontDestroyOnLoad(NeverDel);
            created = true;
        }
        /*else if (created) 
        {
            Destroy(NeverDel);
            
        }*/
        
            
       
    }
    // Update is called once per frame
    void Update()
    {
        /*if (SceneManager.GetActiveScene().name == "SampleScene" && neverDelete.exit == false)
        {
            Player2.SetActive(false);
        }
        else if (neverDelete.exit == true) 
        {
            Player2.SetActive(true);
            Destroy(Player);
        }*/
    }
}
