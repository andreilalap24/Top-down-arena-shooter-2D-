using UnityEngine;

[DefaultExecutionOrder(1000)]
public class CameraShake : MonoBehaviour
{
    public static CameraShake I;

    public float maxAngle = 2.5f;     // pinakamalaking pag-ikot (degrees)
    public float decay = 1.8f;        // bilis ng paghina
    public float frequency = 22f;

    float trauma;
    float seed;
    bool shaking;
    Quaternion baseRot;

    void Awake()
    {
        I = this;
        seed = Random.value * 100f;
    }

    public static void Shake(float amount)
    {
        if (I != null) I.trauma = Mathf.Clamp01(I.trauma + amount);
    }

    void LateUpdate()
    {
        // kapag naka-pause o tapos na, ibalik ang normal na pag-ikot
        if (Time.timeScale == 0f)
        {
            Stop();
            trauma = 0f;
            return;
        }

        if (trauma <= 0f)
        {
            Stop();
            return;
        }

        if (!shaking)
        {
            baseRot = transform.rotation;
            shaking = true;
        }

        float power = trauma * trauma;
        float time = Time.time * frequency;

        float x = (Mathf.PerlinNoise(seed, time) * 2f - 1f) * maxAngle * power;
        float y = (Mathf.PerlinNoise(seed + 10f, time) * 2f - 1f) * maxAngle * power;
        float z = (Mathf.PerlinNoise(seed + 20f, time) * 2f - 1f) * maxAngle * 0.5f * power;

        transform.rotation = baseRot * Quaternion.Euler(x, y, z);

        trauma = Mathf.Max(0f, trauma - decay * Time.deltaTime);
    }

    void Stop()
    {
        if (!shaking) return;
        transform.rotation = baseRot;
        shaking = false;
    }
}