using System.Collections;
using UnityEngine;

public class CanvaToEnterStore : MonoBehaviour
{
    public Mission mission;
    public GameObject Store;

    void Start()
    {
        Store.SetActive(false);
        StartCoroutine(WaitAndActivateStore());


    }
    IEnumerator WaitAndActivateStore()
    {
        yield return StartCoroutine(mission.Call()); 
        Store.SetActive(true); 
    }

}
