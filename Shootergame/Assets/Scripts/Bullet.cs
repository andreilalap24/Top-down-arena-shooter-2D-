using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed = 25f;
    public float lifetime = 3f;
    public int damage = 10;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        // huwag pansinin ang player, at ang mga trigger tulad ng XP orb at portal
        if (other.CompareTag("Player")) return;
        if (other.isTrigger) return;

        Health h = other.GetComponentInParent<Health>();
        if (h != null) h.TakeDamage(damage);

        Destroy(gameObject);
    }
}