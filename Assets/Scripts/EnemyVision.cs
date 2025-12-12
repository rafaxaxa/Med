using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyVision : MonoBehaviour
{
    [Header("Configuração da Visão")]
    public float raioVisao = 8f;
    public bool playper = false;
    [Range(0, 180)]
    public float anguloVisao = 60f;       
    public Transform jogador;
    public LayerMask obstaculos;
    public float alturaVisao = 1.5f;

    private bool isGameOver = false;


    void Update()
    {
        DetectarJogador();
    }

    void DetectarJogador()
    {
        Vector3 origem = transform.position + Vector3.up * 1.5f;

        Vector3 dirJogador = (jogador.position - origem).normalized;

        float dist = Vector3.Distance(origem, jogador.position);
        if (dist > raioVisao) return;

        float angulo = Vector3.Angle(transform.forward, dirJogador);
        if (angulo > anguloVisao * 0.5f) return;

        if (Physics.Raycast(origem, dirJogador, out RaycastHit hit, raioVisao, obstaculos))
        {
            if (hit.transform == jogador)
            {
                Debug.Log("player per");
                SceneManager.LoadScene("PlayAgain");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        float alturaVisao = 2f;
        Vector3 origem = transform.position + Vector3.up * alturaVisao;

        Gizmos.color = Color.yellow;

        // Esfera elevada
        Gizmos.DrawWireSphere(origem, raioVisao);

        // Ângulos do cone
        Vector3 left = Quaternion.Euler(0, -anguloVisao * 0.5f, 0) * transform.forward;
        Vector3 right = Quaternion.Euler(0, anguloVisao * 0.5f, 0) * transform.forward;

        // Linhas partindo da nova origem
        Gizmos.DrawLine(origem, origem + left * raioVisao);
        Gizmos.DrawLine(origem, origem + right * raioVisao);
    }
    
}
