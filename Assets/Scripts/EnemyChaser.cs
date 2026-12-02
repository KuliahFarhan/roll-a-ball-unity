using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public sealed class EnemyChaser : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private RoundHud round;

    private NavMeshAgent agent;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        agent.enabled = true;
    }

    private void Update()
    {
        if (agent.isOnNavMesh)
            agent.SetDestination(target.position);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject == target.gameObject)
            round.Lose();
    }

    public void Stop()
    {
        enabled = false;
        if (agent.isOnNavMesh)
            agent.isStopped = true;
    }
}
