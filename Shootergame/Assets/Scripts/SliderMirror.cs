using UnityEngine;
using UnityEngine.UI;

public class SliderMirror : MonoBehaviour
{
    public Slider source;
    public StatBar bar;

    void Update()
    {
        if (source == null || bar == null) return;
        bar.Set(source.value, source.maxValue, null);
    }
}