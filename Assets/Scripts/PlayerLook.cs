
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    public float sensitivity = 2f;
    

    float xRotation = 0f;


    void Start()
    {
        //Cursor.lockState = CursorLockMode.Locked;  
        Cursor.visible = false;
    }
    private Camera cam; 

    [SerializeField]
    private float sensivityX, sensivityY; 
    private float rotationX = 0;

    private void Awake()
    {
        cam = Camera.main; //atribui à camera principal
    }


    public void LookProcess(Vector2 input)
    {
        float mouseX = input.x;
        float mouseY = input.y;

        rotationX -= (mouseY * Time.deltaTime) * sensivityY; 
        rotationX = Mathf.Clamp(rotationX, -80f, 80f); 

        cam.transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.Rotate(Vector3.up * (mouseX * Time.deltaTime) * sensivityY);
    }
    
}
