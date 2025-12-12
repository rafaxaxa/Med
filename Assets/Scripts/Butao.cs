using UnityEngine;

public class Butao : MonoBehaviour
{

    public AudioSource somBotao;
    public AudioSource Inicio;
    private bool jogadorPorPerto = false;
    public bool poli = false;

    void Update()
    {
        
        if (jogadorPorPerto && Input.GetKeyDown(KeyCode.E))
        {
            Inicio.Stop();
            somBotao.Play();
            poli=true;

            Debug.Log("butt");

        }
        
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPorPerto = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            jogadorPorPerto = false;
        }
    }

}
