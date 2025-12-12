using System.Collections.Specialized;
using UnityEngine;

public class ChangeClotes : MonoBehaviour
{
    private Transform Cab;
    private Transform pl;

    public GameObject Doctor;
    public GameObject Suit;


    private float dis = 5f;

    private GameObject activePlayer;
    private CameraFolow camFollow;

    private Camera mainCam;

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()
    {

        

    }
    void Start()
    {
        Cab = GameObject.FindGameObjectWithTag("cabinet").transform;
        pl = GameObject.FindGameObjectWithTag("Player").transform;

        Doctor.SetActive(false);
        Suit.SetActive(true);

        // referência à main camera
        mainCam = Camera.main;

        // no início, usar o Suit como jogador ativo
        activePlayer = Suit;
        AttachCameraTo(activePlayer);

        mainCam = Camera.main;

        if (mainCam == null)
        {
            Debug.LogError("Nenhuma câmera com a tag 'MainCamera' encontrada na cena!");
        }
        else
        {
            activePlayer = Suit;
            AttachCameraTo(activePlayer);
        }

    }

    void Update()
    {
        float dist = Vector3.Distance(pl.position, Cab.position);

        if (dist <= dis && Input.GetKeyDown(KeyCode.E))
        {
            Suit.SetActive(false);
            Doctor.SetActive(true);
            SwitchPlayer();
        }
    }

    void SwitchPlayer()
    {


        // reposicionar a câmera no novo player
        AttachCameraTo(activePlayer);

        // atualizar a referência de pl (para medir distância)
        pl = activePlayer.transform;
    }

    void AttachCameraTo(GameObject player)
    {
        // põe a camera como filha do player
        mainCam.transform.SetParent(player.transform);

        // define a posição relativa da câmera (na cabeça do modelo)
        mainCam.transform.localPosition = new Vector3(0f, 1.6f, 0.4f);
        mainCam.transform.localRotation = Quaternion.identity;
    }
}