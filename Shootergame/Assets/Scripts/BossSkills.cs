using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class BossSkills : MonoBehaviour
{
    [Header("Telegraph (pulang babala)")]
    public GameObject circleTelegraph;
    public GameObject lineTelegraph;

    [Header("General")]
    public float skillCooldown = 3.5f;
    public float phase2Cooldown = 2f;
    public float turnTime = 0.3f;
    public float phase2AnimSpeed = 1.15f;

    [Header("Animator state names (dapat eksaktong tugma)")]
    public string idleState = "Idle";
    public string slamState = "Slam";
    public string summonState = "Summon";

    [Header("Ground Slam")]
    public float slamTriggerRange = 9f;
    public float slamRadius = 5f;
    public float phase2SlamRadius = 7f;
    [Range(0.1f, 0.95f)] public float slamHitPoint = 0.5f;
    public float fallbackSlamTime = 1.5f;
    public int slamDamage = 20;

    [Header("Slam lunge (paglapit habang nagsa-slam)")]
    public float slamLungeDistance = 5f;    // pinakamalayong lalakbayin
    public float slamStopShort = 2f;        // hihinto nang ganito kalayo bago sa player
    public float slamJumpHeight = 3f;     // taas ng talon
    public float slamScalePop = 0.15f;    // paglaki sa tuktok ng talon (para kita sa top-down na kamera)
    [Range(0f, 0.9f)] public float slamLungeStart = 0.12f;   // saan sa animation magsisimulang lumipat

    [Header("Ground crack (pagkatapos ng slam)")]
    public GameObject crackPrefab;
    public float crackForward = 1.5f;
    public float crackScale = 1.1f;

    [Header("Charge")]
    public float chargeMinRange = 6f;
    public float chargeMaxDistance = 18f;
    public float chargeWindup = 0.8f;
    public float chargeSpeed = 12f;
    public float chargeHitRange = 2.2f;
    public int chargeDamage = 20;

    [Header("Summon")]
    public GameObject[] minionPrefabs;
    public int minionCount = 4;
    public int phase2MinionCount = 7;
    public float summonCooldown = 12f;
    [Range(0.1f, 0.95f)] public float summonPoint = 0.5f;
    public float fallbackSummonTime = 1.5f;

    Health health;
    Animator animator;
    NavMeshAgent agent;
    EnemyAI ai;
    Transform player;
    Health playerHealth;
    PlayerController playerController;

    bool busy;
    bool phase2;
    float nextSkillTime;
    float lastSummonTime = -100f;

    float normalSpeed;
    float normalAccel;
    float normalStopping;
    float originalBaseOffset;
    Vector3 originalScale;

    void Start()
    {
        health = GetComponent<Health>();
        animator = GetComponent<Animator>();
        agent = GetComponent<NavMeshAgent>();
        ai = GetComponent<EnemyAI>();

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
            playerHealth = p.GetComponent<Health>();
            playerController = p.GetComponent<PlayerController>();
        }

        normalSpeed = agent.speed;
        normalAccel = agent.acceleration;
        normalStopping = agent.stoppingDistance;
        originalBaseOffset = agent.baseOffset;
        originalScale = transform.localScale;

        nextSkillTime = Time.time + 2.5f;

        health.onDeath.AddListener(() =>
        {
            StopAllCoroutines();
            agent.baseOffset = originalBaseOffset;
            transform.localScale = originalScale;
            enabled = false;
        });
    }

    void Update()
    {
        if (player == null || busy) return;

        if (!phase2 && health.current <= health.maxHealth * 0.5f)
            EnterPhase2();

        if (Time.time < nextSkillTime) return;

        StartCoroutine(UseSkill(ChooseSkill()));
    }

    int ChooseSkill()
    {
        float d = FlatDistance(player.position, transform.position);
        var options = new List<int>();

        if (d <= slamTriggerRange) options.Add(0);   // Slam
        if (d >= 5f && d <= slamTriggerRange) options.Add(0);   // dagdag na tsansa kapag may layo para sa talon
        if (d >= chargeMinRange) options.Add(1);     // Charge
        if (minionPrefabs.Length > 0 && Time.time - lastSummonTime >= summonCooldown)
            options.Add(2);                          // Summon

        if (options.Count == 0) return 0;
        return options[Random.Range(0, options.Count)];
    }

    IEnumerator UseSkill(int skill)
    {
        busy = true;
        if (ai != null) ai.enabled = false;
        agent.isStopped = true;
        agent.ResetPath();
        agent.velocity = Vector3.zero;
        animator.SetFloat("Speed", 0f);

        if (skill == 0) yield return StartCoroutine(Slam());
        else if (skill == 1) yield return StartCoroutine(Charge());
        else yield return StartCoroutine(Summon());

        animator.ResetTrigger("Slam");
        animator.ResetTrigger("Roar");
        animator.ResetTrigger("Charge");
        animator.CrossFadeInFixedTime(idleState, 0.2f, 0);
        yield return new WaitForSeconds(0.2f);

        agent.speed = normalSpeed;
        agent.acceleration = normalAccel;
        agent.stoppingDistance = normalStopping;
        agent.isStopped = false;
        if (ai != null) ai.enabled = true;

        nextSkillTime = Time.time + (phase2 ? phase2Cooldown : skillCooldown);
        busy = false;
    }

    // ---------- SKILL 1: GROUND SLAM (may lunge) ----------
    IEnumerator Slam()
    {
        float r = phase2 ? phase2SlamRadius : slamRadius;
        yield return StartCoroutine(FacePlayerSmooth(turnTime));

        // saan lalapag ang boss
        Vector3 start = transform.position;
        Vector3 toPlayer = player.position - start;
        toPlayer.y = 0f;
        float distToPlayer = toPlayer.magnitude;
        Vector3 dir = distToPlayer > 0.01f ? toPlayer / distToPlayer : transform.forward;
        float lunge = Mathf.Clamp(distToPlayer - slamStopShort, 0f, slamLungeDistance);
        Vector3 landing = start + dir * lunge;

        // pulang bilog sa lalapagan
        GameObject tele = null;
        if (circleTelegraph != null)
        {
            tele = Instantiate(circleTelegraph, landing + Vector3.up * 0.05f, Quaternion.identity);
            tele.transform.localScale = new Vector3(r * 2f, 0.01f, r * 2f);
        }

        float moved = 0f;

        yield return StartCoroutine(PlayState("Slam", slamState, slamHitPoint,
            () =>
            {
                // bagsak ng hampas
                agent.baseOffset = originalBaseOffset;
                transform.localScale = originalScale;
                if (tele != null) Destroy(tele);

                CameraShake.Shake(0.5f);
                AudioManager.BossSlam();
                SpawnCrack(r);

                bool jumped = playerController != null && playerController.IsAirborne;
                if (playerHealth != null && !jumped &&
                    FlatDistance(player.position, transform.position) <= r)
                    playerHealth.TakeDamage(slamDamage);
            },
            fallbackSlamTime,
            t =>
            {
                // lumilipat pasulong mula slamLungeStart hanggang slamHitPoint
                if (lunge <= 0f || !agent.isOnNavMesh) return;

                float k = Mathf.InverseLerp(slamLungeStart, slamHitPoint, t);
                float eased = k * k * (3f - 2f * k);        // malambot ang simula at dulo
                float step = eased - moved;
                moved = eased;

                if (step > 0f) agent.Move(dir * lunge * step);

                // arko ng talon: tumataas sa gitna, bumabagsak sa hampas
                float arc = Mathf.Sin(Mathf.PI * Mathf.Clamp01(k));
                agent.baseOffset = originalBaseOffset + slamJumpHeight * arc;
                transform.localScale = originalScale * (1f + slamScalePop * arc);
            }));

        if (tele != null) Destroy(tele);
        agent.baseOffset = originalBaseOffset;
        transform.localScale = originalScale;
    }

    void SpawnCrack(float radius)
    {
        if (crackPrefab == null) return;

        Vector3 pos = transform.position + transform.forward * crackForward;
        pos.y = transform.position.y + 0.03f;

        GameObject c = Instantiate(crackPrefab, pos, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));

        float d = radius * 2f * crackScale;
        c.transform.localScale = new Vector3(d, 1f, d);
    }

    // ---------- SKILL 2: CHARGE ----------
    IEnumerator Charge()
    {
        yield return StartCoroutine(FacePlayerSmooth(turnTime));

        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) dir = transform.forward;

        float dist = Mathf.Min(dir.magnitude, chargeMaxDistance);
        Vector3 end = transform.position + dir.normalized * dist;

        if (lineTelegraph != null)
        {
            Vector3 mid = (transform.position + end) / 2f + Vector3.up * 0.05f;
            GameObject t = Instantiate(lineTelegraph, mid, Quaternion.LookRotation(dir.normalized));
            t.transform.localScale = new Vector3(2f, 0.01f, dist);
            Destroy(t, chargeWindup);
        }

        yield return new WaitForSeconds(chargeWindup);

        animator.SetTrigger("Charge");
        AudioManager.BossCharge();

        agent.isStopped = false;
        agent.speed = chargeSpeed;
        agent.acceleration = 60f;
        agent.stoppingDistance = 0f;
        agent.SetDestination(end);

        float timer = 0f;
        bool hit = false;

        while (timer < 2f)
        {
            timer += Time.deltaTime;

            if (!hit && playerHealth != null &&
                FlatDistance(player.position, transform.position) <= chargeHitRange)
            {
                playerHealth.TakeDamage(chargeDamage);
                hit = true;
            }

            if (!agent.pathPending && agent.remainingDistance <= 0.6f) break;

            yield return null;
        }

        agent.ResetPath();
        agent.velocity = Vector3.zero;
        yield return new WaitForSeconds(0.2f);
    }

    // ---------- SKILL 3: SUMMON ----------
    IEnumerator Summon()
    {
        lastSummonTime = Time.time;
        yield return StartCoroutine(FacePlayerSmooth(turnTime));

        yield return StartCoroutine(PlayState("Roar", summonState, summonPoint, SpawnMinions, fallbackSummonTime));
    }

    void SpawnMinions()
    {
        AudioManager.BossRoar();

        int count = phase2 ? phase2MinionCount : minionCount;

        for (int i = 0; i < count; i++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float dist = Random.Range(3f, 6f);
            Vector3 candidate = transform.position +
                new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

            if (NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
            {
                GameObject prefab = minionPrefabs[Random.Range(0, minionPrefabs.Length)];
                Instantiate(prefab, hit.position, Quaternion.identity);
            }
        }
    }

    // ---------- SUMUNOD SA ANIMATION ----------
    // onTick: tinatawag bawat frame habang nasa state (may normalizedTime)
    // onHit: tinatawag kapag umabot sa hitPoint
    IEnumerator PlayState(string trigger, string state, float hitPoint,
                          System.Action onHit, float fallbackTime,
                          System.Action<float> onTick = null)
    {
        animator.SetTrigger(trigger);

        float wait = 0f;
        while (wait < 1f && !TryGetState(state, out _))
        {
            wait += Time.deltaTime;
            yield return null;
        }

        if (!TryGetState(state, out _))
        {
            Debug.LogWarning("Hindi nahanap ang Animator state: " + state);
            yield return new WaitForSeconds(fallbackTime * hitPoint);
            onHit?.Invoke();
            yield return new WaitForSeconds(fallbackTime * (1f - hitPoint));
            yield break;
        }

        bool hit = false;

        while (true)
        {
            if (!TryGetState(state, out AnimatorStateInfo info)) break;

            onTick?.Invoke(info.normalizedTime);

            if (!hit && info.normalizedTime >= hitPoint)
            {
                hit = true;
                onHit?.Invoke();
            }

            if (info.normalizedTime >= 0.95f) break;

            yield return null;
        }

        if (!hit) onHit?.Invoke();
    }

    bool TryGetState(string state, out AnimatorStateInfo info)
    {
        AnimatorStateInfo cur = animator.GetCurrentAnimatorStateInfo(0);
        if (cur.IsName(state))
        {
            info = cur;
            return true;
        }

        if (animator.IsInTransition(0))
        {
            AnimatorStateInfo next = animator.GetNextAnimatorStateInfo(0);
            if (next.IsName(state))
            {
                info = next;
                return true;
            }
        }

        info = default;
        return false;
    }

    // ---------- PHASE 2 ----------
    void EnterPhase2()
    {
        phase2 = true;

        agent.speed *= 1.3f;
        normalSpeed = agent.speed;
        animator.speed = phase2AnimSpeed;

        foreach (Renderer r in GetComponentsInChildren<Renderer>())
        {
            foreach (Material m in r.materials)
            {
                if (m.HasProperty("_BaseColor"))
                    m.SetColor("_BaseColor", Color.Lerp(m.GetColor("_BaseColor"), Color.red, 0.4f));
            }
        }
    }

    // ---------- TULONG ----------
    IEnumerator FacePlayerSmooth(float time)
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude < 0.01f) yield break;

        Quaternion start = transform.rotation;
        Quaternion target = Quaternion.LookRotation(dir);

        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            transform.rotation = Quaternion.Slerp(start, target, t / time);
            yield return null;
        }
    }

    float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
}