using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    public float speed = 10f;
    public int damage = 10;
    public float lifeTime = 6f;

    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.isTrigger) return;                                 // bala ng player, XP orb, portal
        if (other.GetComponentInParent<EnemyAI>() != null) return;   // huwag tamaan ang kalaban

        Health h = other.GetComponentInParent<Health>();
        if (h != null) h.TakeDamage(damage);

        Destroy(gameObject); // tumama sa player o sa pader/prop
    }
}