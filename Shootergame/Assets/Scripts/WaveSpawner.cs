using UnityEngine;
using UnityEngine.AI;

public class WaveSpawner : MonoBehaviour
{
    [Header("Fallback (kung walang makitang lugar sa paligid ng player)")]
    public Transform[] spawnPoints;

    [Header("Swarm settings")]
    public float spawnInterval = 0.6f;
    public int batchSize = 3;
    public int maxAlive = 60;
    public float minSpawnDistance = 12f;
    public float maxSpawnDistance = 18f;

    GameObject[] pool;
    int toSpawn;
    int alive;
    float timer;
    float hpMult = 1f;
    float dmgMult = 1f;
    float speedMult = 1f;
    Transform player;
    NavMeshPath path;

    public int Alive => alive;
    public int Remaining => toSpawn;

    void Awake()
    {
        path = new NavMeshPath();
    }

    public void StartWave(int count, GameObject[] enemyPool, float hp, float dmg, float speed = 1f)
    {
        toSpawn = count;
        pool = enemyPool;
        hpMult = hp;
        dmgMult = dmg;
        speedMult = speed;
        timer = 0f;
    }

    void Update()
    {
        if (toSpawn <= 0 || pool == null || pool.Length == 0) return;

        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        timer -= Time.deltaTime;
        if (timer > 0f) return;
        timer = spawnInterval;

        for (int i = 0; i < batchSize && toSpawn > 0 && alive < maxAlive; i++)
            SpawnOne();
    }

    void SpawnOne()
    {
        Vector3 pos;
        Quaternion rot = Quaternion.identity;

        if (!TryGetRingPosition(out pos))
        {
            if (spawnPoints == null || spawnPoints.Length == 0) return;
            Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
            pos = sp.position;
            rot = sp.rotation;
        }

        GameObject prefab = pool[Random.Range(0, pool.Length)];
        GameObject e = Instantiate(prefab, pos, rot);

        Health h = e.GetComponent<Health>();
        h.Scale(hpMult);

        EnemyAI ai = e.GetComponent<EnemyAI>();
        if (ai != null)
        {
            ai.ScaleDamage(dmgMult);
            ai.ScaleSpeed(speedMult);
        }

        alive++;
        toSpawn--;
        h.onDeath.AddListener(() => alive--);
    }

    bool TryGetRingPosition(out Vector3 result)
    {
        result = Vector3.zero;
        if (player == null) return false;

        for (int i = 0; i < 8; i++)
        {
            float angle = Random.value * Mathf.PI * 2f;
            float dist = Random.Range(minSpawnDistance, maxSpawnDistance);
            Vector3 candidate = player.position +
                new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * dist;

            if (!NavMesh.SamplePosition(candidate, out NavMeshHit hit, 3f, NavMesh.AllAreas))
                continue;

            if (!NavMesh.CalculatePath(hit.position, player.position, NavMesh.AllAreas, path))
                continue;
            if (path.status != NavMeshPathStatus.PathComplete)
                continue;

            result = hit.position;
            return true;
        }

        return false;
    }
}