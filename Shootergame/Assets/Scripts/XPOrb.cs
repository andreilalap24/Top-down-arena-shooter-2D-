using UnityEngine;

public class XPOrb : MonoBehaviour
{
    public int value = 1;
    public float magnetRange = 4f;
    public float speed = 10f;
    public float pickupRange = 1f;

    Transform player;

    void Start()
    {
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) player = p.transform;
    }

    void Update()
    {
        if (player == null) return;

        Vector3 to = player.position - transform.position;
        to.y = 0f;
        float d = to.magnitude;

        if (d <= pickupRange)
        {
            PlayerXP.I.AddXP(value);
            AudioManager.XpPickup();
            Destroy(gameObject);
            return;
        }

        if (d <= magnetRange)
            transform.position += to.normalized * speed * Time.deltaTime;
    }
}