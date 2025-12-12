using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using JetBrains.Annotations;

public class MedicationBox : MonoBehaviour
{
    public int n=175;
    public float distance = 5f;
    public GameObject box;
    public GameObject Seringa;
    private bool isActive = false;

    public Button b0, b1,b2,b3,b4,b5,b6,b7,b8,b9;

    public  TMP_Text t1, t7, t5;

    private string Code = "";
    private string goodcode = "175";

    private List<int> sequenciaCorreta = new List<int> { 1, 7, 5 };
    private List<int> sequenciaAtual = new List<int>();

    public bool deu=false;

    void Awake()
    {
        box.SetActive(false);
        Seringa.SetActive(false);
    }
    void Start()
    {


        b0.onClick.AddListener(() => Contagem(0));
        b1.onClick.AddListener(() => Contagem(1));
        b2.onClick.AddListener(() => Contagem(2));
        b3.onClick.AddListener(() => Contagem(3));
        b4.onClick.AddListener(() => Contagem(4));
        b5.onClick.AddListener(() => Contagem(5));
        b6.onClick.AddListener(() => Contagem(6));
        b7.onClick.AddListener(() => Contagem(7));
        b8.onClick.AddListener(() => Contagem(8));
        b9.onClick.AddListener(() => Contagem(9));

    }


    private void Update()
    {






    }




    private void OnTriggerStay(Collider other){

        if (other.CompareTag("Player"))
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                Cursor.visible = true;
                box.SetActive(true);

                  
            }
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                    box.SetActive(false);
                Cursor.visible = false;
            }  
        }
       

            
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            box.SetActive(false);
            Cursor.visible = false;
        }
    }

    public void Contagem(int choise)
    {
        
        
        sequenciaAtual.Add(choise);
        if (sequenciaAtual.Count > sequenciaCorreta.Count)
        {
            Debug.Log("Sequência longa.");
            sequenciaAtual.Clear();
            return;
        }
        for (int i = 0; i < sequenciaAtual.Count; i++)
        {
            if (sequenciaAtual[i] != sequenciaCorreta[i])
            {                
                Debug.Log("Num errado");
                sequenciaAtual.Clear();
                return;

            }
        }

        if (sequenciaAtual.Count == sequenciaCorreta.Count) {

            box.SetActive(false);
            Seringa.SetActive(true);

            deu = true;
        }

    }


}