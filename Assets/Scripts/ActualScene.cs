using UnityEngine;
using UnityEngine.SceneManagement;

public class ActualScene : MonoBehaviour
{
    public bool hosp;


    private void Awake()
    {

        DontDestroyOnLoad(this.gameObject);
    }
    private void Start()
    {
         string sceneName = SceneManager.GetActiveScene().name;
        int sceneIndex = SceneManager.GetActiveScene().buildIndex;
        if (sceneName == "Hospital")
        {
            hosp = true;
        }
        else
            hosp = false;

            
    
    }
   
    }


