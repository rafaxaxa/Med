using UnityEngine;

public class AnimationPlayer1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    Animator PlayerAnim;
    private void Awake()
    {
        PlayerAnim = GetComponent<Animator>();
    }

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))
        {

            PlayerAnim.SetBool("Walking", true);

        }
        else {
            PlayerAnim.SetBool("Walking", false);
        }

    }
}
