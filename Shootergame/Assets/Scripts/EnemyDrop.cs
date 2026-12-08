using UnityEngine;

[RequireComponent(typeof(Health))]
public class EnemyDrop : MonoBehaviour
{
    public GameObject orbPrefab;
    public int xpValue = 1;

    void Awake()
    {
        GetComponent<Health>().onDeath.AddListener(Drop);
    }

    void Drop()
    {
        if (orbPrefab == null) return;

        GameObject orb = Instantiate(orbPrefab, transform.position + Vector3.up * 0.5f, Quaternion.identity);
        orb.GetComponent<XPOrb>().value = xpValue;
    }
}