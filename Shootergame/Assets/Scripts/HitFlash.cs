using UnityEngine;

public class HitFlash : MonoBehaviour
{
    public float duration = 0.08f;
    public float intensity = 2.5f;

    Renderer[] renderers;
    MaterialPropertyBlock mpb;
    float timer;

    static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    static readonly int ColorId = Shader.PropertyToID("_Color");

    void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>();
        mpb = new MaterialPropertyBlock();
    }

    public void Flash()
    {
        timer = duration;
        Apply(true);
    }

    void Update()
    {
        if (timer <= 0f) return;

        timer -= Time.deltaTime;
        if (timer <= 0f) Apply(false);
    }

    void Apply(bool on)
    {
        foreach (Renderer r in renderers)
        {
            if (r == null) continue;

            if (on)
            {
                r.GetPropertyBlock(mpb);
                Color c = new Color(intensity, intensity, intensity, 1f);
                mpb.SetColor(BaseColorId, c);
                mpb.SetColor(ColorId, c);
                r.SetPropertyBlock(mpb);
            }
            else
            {
                r.SetPropertyBlock(null);
            }
        }
    }
}