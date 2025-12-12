using UnityEngine;

public class Movement : MonoBehaviour
{
    private CharacterController controller; 

    [SerializeField]
    private float speed, jumpHeight; 
    private const float gravitity = -50f; 
    private Animator animator;


    private Vector3 velocity; 

    private void Start()
    {
        animator =GetComponent<Animator>();
        controller = GetComponent<CharacterController>(); //atribuição da componente
    }

    /// <summary>
    /// Este método é responsável pelo processo de movimento do jogador
    /// </summary>
    /// <param name="input">Variável do tipo Vector2 que representa a direção para a qual o jogador se está a mexer.</param>
    /// 

    private void Update()
    {
        Vector2 moveInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));

        MoveProcess(moveInput);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Jump();
        }
    }
    public void MoveProcess(Vector2 input)
    {
        Vector3 direction = Vector3.zero; //inicializa a direção do jogador a 0

        //converte o Vector2 para um Vector3
        direction.x = input.x;
        direction.z = input.y;

        //transforma a direção do jogador
        controller.Move(transform.TransformDirection(direction * speed * Time.deltaTime));
        velocity.y += gravitity * Time.deltaTime; //adiciona gravidade ao jogador

        //verifica se o jogador está no chão
        if (velocity.y < 0 && controller.isGrounded)
        {
            velocity.y = -2f;
        }

        controller.Move(velocity * Time.deltaTime); //move o jogador

        bool isWalking = input.magnitude > 0;
        animator.SetBool("isWalking", isWalking);

        if (isWalking) {

            animator.SetFloat("MoveX", input.x);
            animator.SetFloat("MoveY", input.y);
        }

        
    }

    /// <summary>
    /// Este é o método responsável pelo salto do jogador
    /// </summary>
    public void Jump()
    {
        if (controller.isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * gravitity * -3.0f); //cálculo para o salto do jogador
        }
    }

}
