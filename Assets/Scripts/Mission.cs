using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Mission : MonoBehaviour
{
    public AudioClip audiophone;
    public AudioClip audioIhave;
    public AudioClip audioacept;
    public GameObject E;
    public AudioSource Source;
    

    void Start()
    {
        StartCoroutine(Call());
    }

    

    public IEnumerator Call()
    {
        E.gameObject.SetActive(false);
        
        yield return new WaitForSeconds(10f);


        Source.clip = audiophone;
        Source.Play();

        yield return new WaitForSeconds(audiophone.length);

        Source.clip=audioIhave;
        Source.Play();

        yield return new WaitForSeconds(audioIhave.length);

        E.gameObject.SetActive(true);
        

        yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.E));

        Source.clip = audioacept;
        Source.Play();

        E.gameObject.SetActive(false);

        

    }
}
