using TMPro;
using UnityEngine;

public class LevelSelectScreen : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI level1HighScoreText;
    [SerializeField] private TextMeshProUGUI level2HighScoreText;
    [SerializeField] private TextMeshProUGUI level3HighScoreText;

    public void UpdateHighScoreTexts()
    {
        level1HighScoreText.SetText("High Score: {0}", GlobalLevelInfo.GetHighScore("Level 1"));
        level2HighScoreText.SetText("High Score: {0}", GlobalLevelInfo.GetHighScore("Level 2"));
        level3HighScoreText.SetText("High Score: {0}", GlobalLevelInfo.GetHighScore("Level 3"));
    }
}
