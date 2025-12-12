using UnityEngine;
using UnityEngine.SceneManagement;

public class Menu : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Can.SetActive(false);
        //DontDestroyOnLoad(Can);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene("PlayAgain");
            //Can.SetActive(true);
            //Cursor.visible = true;
            //Cursor.lockState = CursorLockMode.None;
        }
    }
}
