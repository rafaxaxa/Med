using UnityEngine;
using UnityEngine.Rendering;

public class DistGang : MonoBehaviour
{
    public GameObject Inventory;

    public Dialogs dialogs;

    public GameObject Card;
    private Transform pl;
    private Transform gang;
    private float dis = 5f;
    private bool isInRange = false;
    

    private bool StartDia = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        dialogs.Canvas.SetActive(false);
        pl = GameObject.FindGameObjectWithTag("PlayerSt").transform;
        gang = GameObject.FindGameObjectWithTag("gangs").transform;
    }

    // Update is called once per frame
    void Update()
    {
        float dist = Vector3.Distance(pl.position, gang.position);
        
        if (dist <= dis)
        {
            
            if (!StartDia)
            {
                
                Cursor.visible = true;
                Cursor.lockState = CursorLockMode.Confined;
                dialogs.Canvas.SetActive(true);
                Inventory.SetActive(false);
                StartDia = true;
                dialogs.ResetDia();
                
            }           
        }
        else {
            
            StartDia = false;
            Cursor.visible = false;
            dialogs.Canvas.SetActive(false);
            Inventory.SetActive(true);
            
        }


    }
}
