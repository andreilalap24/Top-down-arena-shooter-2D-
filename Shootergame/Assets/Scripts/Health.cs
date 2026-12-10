using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public int maxHealth = 50;
    public int current;
    public bool destroyOnDeath = true;
    public float destroyDelay = 0f;
    public UnityEvent onDeath;

    bool dead;

    void Awake() { current = maxHealth; }

    public void TakeDamage(int amount)
    {
        if (dead) return;

        current -= amount;

        try
        {
            if (FeedbackManager.I != null)
                FeedbackManager.I.OnDamage(this, amount);
        }
        catch (System.Exception e) { Debug.LogException(e); }

        if (current <= 0) Die();
    }

    void Die()
    {
        current = 0;
        dead = true;

        if (GetComponent<BossSkills>() != null)
            Debug.Log("BOSS DIED");

        try { AudioManager.OnDeath(this); }
        catch (System.Exception e) { Debug.LogException(e); }

        try { onDeath.Invoke(); }
        catch (System.Exception e) { Debug.LogException(e); }

        if (destroyOnDeath) Destroy(gameObject, destroyDelay);
    }

    public void Scale(float mult)
    {
        maxHealth = Mathf.RoundToInt(maxHealth * mult);
        current = maxHealth;
    }
}