using UnityEngine;

public class Inventorys : MonoBehaviour
{
    public GameObject Card2;
   public Dialogs Dialogs;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       if (Dialogs.Ho == true)
        {
            Card2.SetActive(true);
        }
        else
        {
            Card2.SetActive(false);
        }
    }
}
