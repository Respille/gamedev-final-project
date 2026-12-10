using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Renderer))]
public class OrbBehavior : MonoBehaviour
{
    [System.NonSerialized] public int targetBeat; // the beat at which the orb will become active

    private static readonly float startBrightness = 0.2f;
    // brightness right before the orb becomes hittable for max points
    private static readonly float beforeHittableBrightness = 0.5f;
    private static readonly float uponHittableBrightness = 2f; // more than 1 is glow effect
    private static readonly float finalBrightness = 1f;

    private bool isHittable = false;
    private Material material;
    private float hue, saturation, brightness;
    private Coroutine raiseBrightnessCoroutine;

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
            StopCoroutine(raiseBrightnessCoroutine);
            ChangeBrightnessTo(uponHittableBrightness);
            StartCoroutine(LowerBrightness());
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
        raiseBrightnessCoroutine = StartCoroutine(RaiseBrightness());
    }

    private void ChangeBrightnessTo(float newBrightness)
    {
        brightness = newBrightness;
        material.color = Color.HSVToRGB(hue, saturation, brightness, true);
    }

    private IEnumerator RaiseBrightness()
    {
        float duration = (float)GlobalLevelInfo.SecondsPerBeat;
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

    private IEnumerator LowerBrightness()
    {
        float duration = (float)GlobalLevelInfo.SecondsPerBeat;
        float elapsed = 0f;
        float newBrightness;

        // when the object gets destroyed, this shouldn't run anymore (I think)
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            newBrightness = Mathf.Lerp(uponHittableBrightness,
                finalBrightness, elapsed / duration);
            ChangeBrightnessTo(newBrightness);
            yield return null;
        }
    }
}
