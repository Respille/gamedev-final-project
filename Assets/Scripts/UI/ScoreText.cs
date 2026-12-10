using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class ScoreText : MonoBehaviour
{
    private TextMeshProUGUI text;

    private void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    private void OnEnable()
    {
        EventSystem.LevelEnterEvent += UpdateText;
        EventSystem.ScoreChangeEvent += UpdateText;
    }

    private void OnDisable()
    {
        EventSystem.LevelEnterEvent -= UpdateText;
        EventSystem.ScoreChangeEvent -= UpdateText;
    }

    private void UpdateText()
    {
        text.SetText($"Score: {Player.GetScore()}");
    }
}
