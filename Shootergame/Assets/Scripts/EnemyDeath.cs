using UnityEngine;
using UnityEngine.AI;

public class EnemyDeath : MonoBehaviour
{
    void Awake()
    {
        GetComponent<Health>().onDeath.AddListener(Die);
    }

    void Die()
    {
        EnemyAI ai = GetComponent<EnemyAI>();
        if (ai != null) ai.enabled = false;

        NavMeshAgent agent = GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        Animator anim = GetComponent<Animator>();
        if (anim != null) anim.SetTrigger("Die");

        foreach (Collider c in GetComponentsInChildren<Collider>())
            c.enabled = false;
    }
}