using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class SanityVignette : MonoBehaviour
{
    public Volume volume;
    public Color mildColor = new Color(0.55f, 0f, 0f);   //red when sanity first drops
    public Color deepColor = new Color(0.07f, 0f, 0f);   //reddish black near zero
    [Range(0f, 1f)] public float maxIntensity = 0.6f;
    public float smooth = 3f;

    Vignette vignette;
    float shown;   //current darkness, 0 to 1

    void Start()
    {
        if (volume != null) volume.profile.TryGet(out vignette);
    }

    void Update()
    {
        if (vignette == null || GameManager.Instance == null) return;

        float target = 1f - GameManager.Instance.Sanity;
        shown = Mathf.Lerp(shown, target, Time.unscaledDeltaTime * smooth);

        vignette.color.value = Color.Lerp(mildColor, deepColor, shown);
        vignette.intensity.value = Mathf.Pow(shown, 0.6f) * maxIntensity;
    }
}