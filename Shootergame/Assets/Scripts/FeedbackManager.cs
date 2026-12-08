using UnityEngine;

public class FeedbackManager : MonoBehaviour
{
    public static FeedbackManager I;

    [Header("Damage numbers")]
    public DamageNumber damageNumberPrefab;
    public int maxNumbers = 30;
    public float enemySize = 1f;
    public float playerSize = 1.2f;
    public float bossSize = 1.4f;
    public Color enemyColor = Color.white;
    public Color playerColor = new Color(1f, 0.3f, 0.3f);
    public Color bossColor = new Color(1f, 0.85f, 0.3f);

    [Header("Camera shake kapag natamaan ang player")]
    public float playerHitShake = 0.2f;

    void Awake()
    {
        I = this;
    }

    // Tinatawag ng Health.TakeDamage
    public void OnDamage(Health h, int amount)
    {
        bool isPlayer = h.CompareTag("Player");
        bool isBoss = h.GetComponent<BossSkills>() != null;

    if (isPlayer)
    {
        CameraShake.Shake(playerHitShake);
        AudioManager.PlayerHurt();
    }
    else
    {
        HitFlash flash = h.GetComponent<HitFlash>();
        if (flash == null) flash = h.gameObject.AddComponent<HitFlash>();
        flash.Flash();
        AudioManager.EnemyHit(isBoss);
    }

        SpawnNumber(h, amount, isPlayer, isBoss);
    }

    void SpawnNumber(Health h, int amount, bool isPlayer, bool isBoss)
    {
        if (damageNumberPrefab == null) return;
        if (DamageNumber.Active >= maxNumbers) return;

        Collider col = h.GetComponent<Collider>();
        Vector3 pos = col != null
            ? new Vector3(col.bounds.center.x, col.bounds.max.y, col.bounds.center.z)
            : h.transform.position + Vector3.up * 2f;

        pos += Vector3.up * 0.4f;
        pos += new Vector3(Random.Range(-0.3f, 0.3f), 0f, Random.Range(-0.2f, 0.2f));

        DamageNumber n = Instantiate(damageNumberPrefab, pos, Quaternion.identity);

        Color c = isPlayer ? playerColor : (isBoss ? bossColor : enemyColor);
        float size = isPlayer ? playerSize : (isBoss ? bossSize : enemySize);
        n.Setup(amount, c, size);
    }
}