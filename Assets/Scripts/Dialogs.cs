using System;
using System.Collections;
using TMPro;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.UI;

public class Dialogs : MonoBehaviour
{

    public GameObject Card; 

    public TMP_Text quest;
    public TMP_Text question;
    public TMP_Text opt1;
    public TMP_Text opt2;
    public TMP_Text opt3;
    public TMP_Text opt4;

    public GameObject Canvas;

    public Button Button1;
    public Button Button2;
    public Button Button3;
    public Button Button4;

    public bool Ho=false;


    public TextMeshProUGUI TMP;
    
    void Start()
    {
        Questionsgang("What do you want?", "Money","Drugs","Hospital card", "Fake credit card");
        Card.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    } 
    public void OptionGangs(string choise)
    {
        if (choise == "Money")
        {
            HospCardCont("You're sure?", "Yes", "No");
        }
        else if (choise == "Drugs")
        {
            HospCardCont("You're sure?", "Yes", "No");
        }
        else if (choise == "Hospital card")
        {
           
            HospCardCont("You're sure?", "Yes ", "No");
        }

        else if (choise == "Fake credit card")
        {
            HospCardCont("You're sure?", "Yes", "No");
        }
        else if (choise == "No")
        {
            NOYes("OK thanks");
        }
        else if (choise == "Yes")
        {
            NOYes("OK thanks");
        }
        else if (choise == "Yes ")
        {
            YesCard("Here's your card, good luck");
        }

    }
    public void Questionsgang(string quest1, string op1, string op2, string op3, string op4)
    {

        question.text = quest1;
        opt1.text = op1;
        opt2.text = op2;
        opt3.text = op3;
        opt4.text = op4;

        Button1.onClick.RemoveAllListeners();
        Button2.onClick.RemoveAllListeners();
        Button3.onClick.RemoveAllListeners();
        Button4.onClick.RemoveAllListeners();


        Button1.onClick.AddListener(() => OptionGangs(op1));
        Button2.onClick.AddListener(() => OptionGangs(op2));
        Button3.onClick.AddListener(() => OptionGangs(op3));
        Button4.onClick.AddListener(() => OptionGangs(op4));

    }

    void HospCardCont(string quest1, string op1, string op2)
    {
        question.text = quest1;
        opt1.text = op1;
        opt2.text = op2;
        Button3.gameObject.SetActive(false);
        Button4.gameObject.SetActive(false);


        Button1.onClick.RemoveAllListeners();
        Button2.onClick.RemoveAllListeners();


        Button1.onClick.AddListener(() => OptionGangs(op1));
        Button2.onClick.AddListener(() => OptionGangs(op2));

    }

    void NOYes(string quest1)
    {
        question.text = quest1;
        
        Button1.gameObject.SetActive(false);
        Button2.gameObject.SetActive(false);
    }
    
    
       public void YesCard(string quest1)
    {
        
        question.text = quest1;
        
        Button1.gameObject.SetActive(false);
        Button2.gameObject.SetActive(false);
        Card.SetActive(true);
        Ho=true;
    }
    public void ResetDia()
    {
        Button1.gameObject.SetActive(true);
        Button2.gameObject.SetActive(true);
        Button3.gameObject.SetActive(true);
        Button4.gameObject.SetActive(true);
        Questionsgang("What do you want?", "Money", "Drugs", "Hospital card", "Fake credit card");
    }
   


}
