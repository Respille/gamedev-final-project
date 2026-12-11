using TMPro;
using UnityEngine;

public class LevelCompleteModal : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI yourScoreText;
    [SerializeField] private TextMeshProUGUI highScoreText;

    private void OnEnable()
    {
        EventSystem.LevelCompleteEvent += UpdateScoreTexts;
    }

    private void OnDisable()
    {
        EventSystem.LevelCompleteEvent -= UpdateScoreTexts;
    }

    private void UpdateScoreTexts()
    {
        yourScoreText.SetText("Your Score: {0}", Player.GetScore());
        highScoreText.SetText("High Score: {0}", GlobalLevelInfo.GetCurrentLevelHighScore());
    }
}
