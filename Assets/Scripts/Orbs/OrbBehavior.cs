using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Renderer))]
public class OrbBehavior : MonoBehaviour
{
    [System.NonSerialized] public int targetBeat; // the beat at which the orb will become active
    public int ScoreValue { get; private set; } = 0;

    private static readonly float startBrightness = 0.2f;
    // brightness right before the orb becomes hittable for max points
    private static readonly float beforeHittableBrightness = 0.5f;
    private static readonly float uponHittableBrightness = 2f; // more than 1 is glow effect
    private static readonly float finalBrightness = 1f;

    private static readonly float startAlpha = 0f;
    private static readonly float beforeHittableAlpha = 0.8f;
    private static readonly float uponHittableAlpha = 1f;
    // fraction of time of the orb being hittable where it is at uponHittableAlpha
    private static readonly float fractionAtUponHittableAlpha = 0.7f;
    private static readonly float finalAlpha = 0f;

    private static readonly int maxScore = 100;
    private static readonly int minScore = 10;

    private bool isHittable = false;
    private Material material;
    private float hue, saturation, brightness;
    private Coroutine beforeHittableCoroutine;

    private void OnEnable()
    {
        EventSystem.BeatEvent += BecomeHittableIfOnBeat;
    }

    private void OnDisable()
    {
        EventSystem.BeatEvent -= BecomeHittableIfOnBeat;
    }

    private void BecomeHittableIfOnBeat(int beat)
    {
        if (isHittable) return;
        if (beat == targetBeat)
        {
            isHittable = true;
            ScoreValue = maxScore;
            StopCoroutine(beforeHittableCoroutine);
            beforeHittableCoroutine = null;
            ChangeBrightnessTo(uponHittableBrightness);
            StartCoroutine(WhileHittable());
        }
    }

    private void Awake()
    {
        material = GetComponent<Renderer>().material;
    }

    private void Start()
    {
        Color.RGBToHSV(material.color, out hue, out saturation, out brightness);
        ChangeBrightnessTo(startBrightness);
        beforeHittableCoroutine = StartCoroutine(BeforeHittable());
    }

    private void ChangeBrightnessTo(float newBrightness)
    {
        brightness = newBrightness;
        material.color = Color.HSVToRGB(hue, saturation, brightness, true);
    }

    private void ChangeAlphaTo(float alpha)
    {
        Color objectColor = material.color;
        objectColor.a = Mathf.Clamp01(alpha);
        material.color = objectColor;
    }

    private IEnumerator BeforeHittable()
    {
        float duration = (float)GlobalLevelInfo.CurrentLevel.orbSpawnDuration;
        float elapsed = 0f;
        float newBrightness, newAlpha;

        while (elapsed < duration && !isHittable)
        {
            elapsed += Time.deltaTime;
            newBrightness = Mathf.Lerp(startBrightness,
                beforeHittableBrightness, elapsed / duration);
            newAlpha = Mathf.Lerp(startAlpha,
                beforeHittableAlpha, elapsed / duration);
            ChangeBrightnessTo(newBrightness);
            ChangeAlphaTo(newAlpha);
            ScoreValue = Mathf.RoundToInt(Mathf.Lerp(minScore,
                maxScore, elapsed / duration));
            yield return null;
        }
    }

    private IEnumerator WhileHittable()
    {
        float duration = (float)GlobalLevelInfo.CurrentLevel.orbHittableDuration;
        float elapsed = 0f;
        float newBrightness, newAlpha;

        // we don't want alpha to start decreasing immediately
        float alphaElapsed = 0f;
        float pointWhereAlphaStartsDecreasing = duration * fractionAtUponHittableAlpha;
        float alphaDuration = duration - pointWhereAlphaStartsDecreasing;

        // when the object gets destroyed, this shouldn't run anymore (I think)
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            alphaElapsed = Mathf.Max(elapsed - pointWhereAlphaStartsDecreasing, 0f);
            newBrightness = Mathf.Lerp(uponHittableBrightness,
                finalBrightness, elapsed / duration);
            newAlpha = Mathf.Lerp(uponHittableAlpha,
                finalAlpha, alphaElapsed / alphaDuration);
            ChangeBrightnessTo(newBrightness);
            ChangeAlphaTo(newAlpha);
            ScoreValue = Mathf.RoundToInt(Mathf.Lerp(maxScore,
                minScore, elapsed / duration));
            yield return null;
        }

        Destroy(gameObject); // if player fails to hit the orb
    }
}
