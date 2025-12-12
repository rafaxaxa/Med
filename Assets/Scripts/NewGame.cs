using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NewGame : MonoBehaviour
{
    
    public Button bContinue;
    public Button NGame;
    private ActualScene atual;
    public GameObject C;

    private void Awake()
    {
    }
    void Start()
    {
        GameObject obj = GameObject.Find("ActualScene");

        atual = obj.GetComponent<ActualScene>();



        Debug.Log("Hosp0");
        bContinue.onClick.AddListener(OnButtonClick);
        NGame.onClick.AddListener(LoadHospital);
    }
    public void Update()
    {

    }
    public void LoadHospital()
    {
        Debug.Log("Hosp1");

        if (atual.hosp)
        {
            Debug.Log("Hosp2");
            SceneManager.LoadScene("Hospital");
        }
        else {
            SceneManager.LoadScene("SampleScene");
        }

    }
    public void OnButtonClick()
    {
        Debug.Log("bra");
    }
}

