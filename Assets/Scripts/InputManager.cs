using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    private Move playerInput; //referência ao mapa de input
    protected Move.OnFootActions onFoot; //referência às ações do onfoot

    //referências aos scripts de movimento
    private Movement movement;
    private PlayerLook look;

    private void Awake()
    {
        playerInput = new Move(); //instancia o mapa de inputs
        onFoot = playerInput.OnFoot; //atribui a componente do onfoot

        //atribui as componentes dos scripts
        movement = GetComponent<Movement>();
        look = GetComponent<PlayerLook>();

        //faz um ponteiro que aponta para o método Jump do script PlayerMovement quando a ação Jump do OnFoot é pressionada
        onFoot.Jump.performed += ctx => movement.Jump();
    }

    private void Update()
    {
        movement.MoveProcess(onFoot.Movement.ReadValue<Vector2>()); //invoca o método movimento
    }

    private void LateUpdate()
    {
        look.LookProcess(onFoot.Look.ReadValue<Vector2>()); //invoca o método do movimento da camera
    }

    //ativa e desativa as ações do OnFoot
    private void OnEnable()
    {
        onFoot.Enable();
    }

    private void OnDisable()
    {
        onFoot.Disable();
    }
}
