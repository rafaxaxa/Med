using UnityEngine;

public class CameraFolow : MonoBehaviour
{

    public Transform target;           // jogador ativo
    public Vector3 offset = new Vector3(0, 5, -7);
    public float smoothSpeed = 10f;

    void LateUpdate()
    {
        if (target == null) return;

        

        // manter a rotação a olhar para o player
        transform.LookAt(target);
    }

}
