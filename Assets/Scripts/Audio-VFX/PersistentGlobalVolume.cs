using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Volume))]
public class PersistentGlobalVolume : MonoBehaviour
{
    public static PersistentGlobalVolume Instance { get; private set; }
    private Volume globalVolume;
    private static ColorAdjustments colorAdjustments;

    // exposure corresponding to min and max brightness values
    private static readonly float minBrightnessExposure = -2f;
    private static readonly float maxBrightnessExposure = 2f;

    // brightness should be between 0 and 100
    public static void SetBrightness(float brightness)
    {
        if (colorAdjustments == null) return;

        float exposure = (brightness / 100)
            * (maxBrightnessExposure - minBrightnessExposure)
            + minBrightnessExposure;

        colorAdjustments.postExposure.overrideState = true;
        colorAdjustments.postExposure.value = exposure;
    }

    private void OnEnable()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            print($"{nameof(PersistentGlobalVolume)} already exists, destroying new instance");
            Destroy(gameObject);
            return;
        }
        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }

    private void OnDisable()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    private void Awake()
    {
        globalVolume = GetComponent<Volume>();
    }

    private void Start()
    {
        bool valid = globalVolume.profile.TryGet(out colorAdjustments);
        if (!valid)
        {
            Debug.LogWarning("Global volume does not have color adjustments, " +
                "so brightness cannot be changed");
        }
    }
}
