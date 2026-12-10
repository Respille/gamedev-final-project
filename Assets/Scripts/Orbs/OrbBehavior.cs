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
    // max and min score if you hit the orb, based on timing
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

    private IEnumerator BeforeHittable()
    {
        float duration = (float)GlobalLevelInfo.CurrentLevel.orbSpawnDuration;
        float elapsed = 0f;
        float newBrightness;

        while (elapsed < duration && !isHittable)
        {
            elapsed += Time.deltaTime;
            newBrightness = Mathf.Lerp(startBrightness,
                beforeHittableBrightness, elapsed / duration);
            ChangeBrightnessTo(newBrightness);
            yield return null;
        }
    }

    private IEnumerator WhileHittable()
    {
        float duration = (float)GlobalLevelInfo.CurrentLevel.orbHittableDuration;
        float elapsed = 0f;
        float newBrightness;

        // when the object gets destroyed, this shouldn't run anymore (I think)
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            newBrightness = Mathf.Lerp(uponHittableBrightness,
                finalBrightness, elapsed / duration);
            ChangeBrightnessTo(newBrightness);
            ScoreValue = Mathf.RoundToInt(Mathf.Lerp(maxScore,
                minScore, elapsed / duration));
            yield return null;
        }

        Destroy(gameObject); // if player fails to hit the orb
    }
}
