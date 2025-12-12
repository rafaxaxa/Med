using UnityEngine;
using UnityEngine.SceneManagement;
using static UnityEditor.Experimental.GraphView.GraphView;

public class NeverDelete : MonoBehaviour
{



    // Start is called once before the first execution of Update after the MonoBehaviour is created

    // Update is called once per frame
    void Awake()
    {
        DontDestroyOnLoad(this.gameObject);

        

    }
    private void Start()
    {

    }
    private void Update()
    {
    }
}
