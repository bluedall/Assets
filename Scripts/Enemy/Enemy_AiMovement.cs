using UnityEngine;
using UnityEngine.AI;
public class Enemy_AiMovement : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] NavMeshAgent agent;
    [SerializeField] Transform destination;
    [Space(8)]
    [Header("ScriptableObject")]
    [SerializeField] GeneralEnemyData GeneralEnemyData;
    [SerializeField] EnemyData EnemyData;
    private void Start()
    {
        agent.speed = EnemyData.Speed;

    }
    private void OnEnable()
    {
        destination = GameObject.FindGameObjectWithTag("EnemyDestination").transform;
       // agent.enabled = true;
        moveToDestination();
    }
    private void OnDisable()
    {
        //agent.enabled = false;
    }
    void Update()
    {
        syncWalkAnimation();
        deactiveEnemy();
    }

    readonly int IsWalk = Animator.StringToHash("IsWalking");
    void syncWalkAnimation()
    {
        if (agent.velocity != Vector3.zero)
        {
            animator.SetBool(IsWalk, true);
        }
        else
        {
            animator.SetBool(IsWalk, false);
        }
    }

    void moveToDestination()
    {
        if (agent.isOnNavMesh)
            agent.SetDestination(destination.position);
    }

    //this will disable enemy when reached to destination.
    void deactiveEnemy()
    {
        if (Vector3.Distance(transform.position, destination.position) < GeneralEnemyData.Distance)
        {
            gameObject.SetActive(false);
        }
    }
}
