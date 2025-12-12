using UnityEngine;
using UnityEngine.AI;

public class EnemyPathFollower : MonoBehaviour
{
    public Transform[] waypoints;
    public Transform[] waypoints2;

    public float speed = 3f;
    public float secspeed = 6f;

    public Butao butao;

    private NavMeshAgent agent;
    private int index1 = 0;
    private int index2 = 0;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        if (butao == null)
            butao = FindObjectOfType<Butao>();
    }

    void Update()
    {
        if (!butao.poli)
        {
            agent.speed = speed;
            FollowPathNavMesh(waypoints, ref index1);
        }
        else
        {
            agent.speed = secspeed;
            FollowPathNavMesh(waypoints2, ref index2);
        }
    }

    void FollowPathNavMesh(Transform[] path, ref int index)
    {
        if (path.Length == 0) return;

        agent.SetDestination(path[index].position);

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            index++;
            if (index >= path.Length)
                index = 0;
        }
    }
}
