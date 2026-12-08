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

        if (FeedbackManager.I != null)
            FeedbackManager.I.OnDamage(this, amount);

        if (current <= 0)
        {
            current = 0;
            dead = true;
            AudioManager.OnDeath(this);
            onDeath.Invoke();
            if (destroyOnDeath) Destroy(gameObject, destroyDelay);
        }
    }

    public void Scale(float mult)
    {
        maxHealth = Mathf.RoundToInt(maxHealth * mult);
        current = maxHealth;
    }
}