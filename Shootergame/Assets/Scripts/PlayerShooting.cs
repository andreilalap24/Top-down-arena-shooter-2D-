using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform muzzlePoint;

    Animator animator;
    PlayerController player;
    float nextFireTime;

    void Start()
    {
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerController>();
    }

    void Update()
    {
        // hindi bumaril habang naka-pause (upgrade menu, game over)
        if (Time.timeScale == 0f) return;

        bool isShooting = Input.GetMouseButton(0);

        animator.SetBool("IsShooting", isShooting);

        if (isShooting && Time.time >= nextFireTime)
        {
            nextFireTime = Time.time + 1f / PlayerStats.I.fireRate;
            Shoot();
        }
    }

    void Shoot()
    {
        AudioManager.Shoot();
        int n = PlayerStats.I.bulletCount;
        float spread = PlayerStats.I.spreadAngle;
        float start = -spread * (n - 1) / 2f;

        Quaternion baseRot = Quaternion.LookRotation(player.AimDirection);

        for (int i = 0; i < n; i++)
        {
            Quaternion rot = baseRot * Quaternion.Euler(0, start + i * spread, 0);
            GameObject b = Instantiate(bulletPrefab, muzzlePoint.position, rot);

            Bullet bullet = b.GetComponent<Bullet>();
            if (bullet != null) bullet.damage = PlayerStats.I.damage;
        }
    }
}