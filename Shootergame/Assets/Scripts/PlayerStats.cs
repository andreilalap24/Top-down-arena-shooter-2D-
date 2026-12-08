using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats I;

    public int damage = 10;
    public float fireRate = 4f;
    public int bulletCount = 1;
    public float spreadAngle = 10f;

    void Awake() { I = this; }
}