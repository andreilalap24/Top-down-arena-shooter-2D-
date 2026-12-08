using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class BossAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;          // opsyonal, kung wala ay sa katawan ng boss
    public int bulletDamage = 12;
    public float bulletSpeed = 10f;

    [Header("Phase 1")]
    public float attackInterval = 3.5f;
    public int ringBullets = 14;
    public int fanBullets = 5;
    public float fanAngle = 15f;

    [Header("Phase 2 (50% HP pababa)")]
    public float phase2Interval = 2.2f;
    public int phase2RingBullets = 22;
    public int phase2FanBullets = 7;
    public float phase2SpeedBoost = 1.3f;

    Health health;
    Animator animator;
    NavMeshAgent agent;
    Transform player;
    float nextAttack;
    bool phase2;
    int patternIndex;

    void Start()
    {
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;

        nextAttack = Time.time + 2f;

        health.onDeath.AddListener(() =>
        {
            StopAllCoroutines();
            enabled = false;
        });
    }

    void Update()
    {
        if (player == null) return;

        if (!phase2 && health.current <= health.maxHealth * 0.5f)
            EnterPhase2();

        if (Time.time < nextAttack) return;
        nextAttack = Time.time + (phase2 ? phase2Interval : attackInterval);

        int patterns = phase2 ? 3 : 2;
        int p = patternIndex % patterns;
        patternIndex++;

        if (animator != null) animator.SetTrigger("Attack");
        StartCoroutine(DoPattern(p));
    }

    void EnterPhase2()
    {
        phase2 = true;

        if (agent != null) agent.speed *= phase2SpeedBoost;

        // pamumula ng katawan
        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                if (m.HasProperty("_BaseColor"))
                    m.SetColor("_BaseColor", Color.Lerp(m.GetColor("_BaseColor"), Color.red, 0.4f));
            }
        }
    }

    IEnumerator DoPattern(int p)
    {
        yield return new WaitForSeconds(0.3f); // sabayan ang animation

        if (p == 0) RingBurst(phase2 ? phase2RingBullets : ringBullets);
        else if (p == 1) AimedFan(phase2 ? phase2FanBullets : fanBullets);
        else yield return StartCoroutine(Spiral());
    }

    void RingBurst(int count)
    {
        float offset = Random.Range(0f, 360f / count);
        for (int i = 0; i < count; i++)
            Fire(offset + i * (360f / count));
    }

    void AimedFan(int count)
    {
        Vector3 dir = player.position - transform.position;
        float baseYaw = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        float start = -fanAngle * (count - 1) / 2f;

        for (int i = 0; i < count; i++)
            Fire(baseYaw + start + i * fanAngle);
    }

    IEnumerator Spiral()
    {
        float angle = Random.Range(0f, 360f);
        for (int i = 0; i < 24; i++)
        {
            Fire(angle);
            angle += 22f;
            yield return new WaitForSeconds(0.06f);
        }
    }

    void Fire(float yaw)
    {
        Vector3 pos = firePoint != null ? firePoint.position : transform.position + Vector3.up * 1f;
        GameObject b = Instantiate(bulletPrefab, pos, Quaternion.Euler(0f, yaw, 0f));

        EnemyBullet eb = b.GetComponent<EnemyBullet>();
        if (eb != null)
        {
            eb.damage = bulletDamage;
            eb.speed = bulletSpeed;
        }
    }
}