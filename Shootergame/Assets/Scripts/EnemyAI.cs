using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public float attackRange = 2f;
    public float attackCooldown = 0.9f;
    public float damageDelay = 0.25f;
    public int damage = 10;
    public float repathInterval = 0.25f;

    [Tooltip("Pangalan ng trigger sa Animator para sa karaniwang atake")]
    public string attackTrigger = "Attack";

    NavMeshAgent agent;
    Animator animator;
    Transform player;
    float nextAttack;
    float nextRepath;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;

        agent.avoidancePriority = Random.Range(30, 70);
        nextRepath = Random.value * repathInterval; // hindi sabay-sabay
    }

    void Update()
    {
        if (player == null || !agent.isOnNavMesh) return;

        if (animator != null)
            animator.SetFloat("Speed", agent.velocity.magnitude);

        float dist = Vector3.Distance(transform.position, player.position);

        if (dist > attackRange)
        {
            agent.isStopped = false;

            if (Time.time >= nextRepath)
            {
                nextRepath = Time.time + repathInterval;
                agent.SetDestination(player.position);
            }
        }
        else
        {
            agent.isStopped = true;

            Vector3 look = new Vector3(player.position.x, transform.position.y, player.position.z);
            transform.LookAt(look);

            if (Time.time >= nextAttack)
            {
                nextAttack = Time.time + attackCooldown;
                if (animator != null) animator.SetTrigger(attackTrigger);
                Invoke(nameof(DealDamage), damageDelay);
            }
        }
    }

    void DealDamage()
    {
        if (!enabled || player == null) return;
        if (Vector3.Distance(transform.position, player.position) > attackRange + 0.5f) return;

        Health h = player.GetComponent<Health>();
        if (h != null) h.TakeDamage(damage);
    }

    public void ScaleDamage(float mult)
    {
        damage = Mathf.RoundToInt(damage * mult);
    }
    public void ScaleSpeed(float mult)
    {
        NavMeshAgent a = GetComponent<NavMeshAgent>();
        if (a != null) a.speed *= mult;
    }
}