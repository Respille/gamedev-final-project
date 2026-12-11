using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class HomeScreenController : MonoBehaviour
{
    public enum Screen
    {
        TitleScreen,
        LevelSelectScreen,
        SettingsScreen
    }
    public static Screen startingScreen = Screen.TitleScreen;

    [SerializeField] private GameObject titleScreen;
    [SerializeField] private GameObject levelSelectScreen;
    [SerializeField] private GameObject settingsScreen;
    [SerializeField] private GameObject exitModal;
    [SerializeField] private LevelSelectScreen levelSelectScript;
    [SerializeField] private SettingsScreen settingsScreenScript;

    public void GoToTitleScreen()
    {
        ChangeScreenTo(Screen.TitleScreen);
    }

    public void GoToLevelSelectScreen()
    {
        ChangeScreenTo(Screen.LevelSelectScreen);
    }

    public void GoToSettingsScreen()
    {
        ChangeScreenTo(Screen.SettingsScreen);
    }

    public void ShowExitModal()
    {
        exitModal.SetActive(true);
    }

    public void HideExitModal()
    {
        exitModal.SetActive(false);
    }

    public void QuitGame()
    {
        #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
        #else
            Application.Quit();
        #endif
    }

    public void GoToLevel1()
    {
        LoadLevel("Level 1");
    }

    public void GoToLevel2()
    {
        LoadLevel("Level 2");
    }

    public void GoToLevel3()
    {
        LoadLevel("Level 3");
    }

    private void Start()
    {
        ChangeScreenTo(startingScreen);
        MusicPlayer.Instance.PlayLoop("Menu Music");
        settingsScreenScript.InitializeSettings();
    }

    private void ChangeScreenTo(Screen screen)
    {
        if (screen == Screen.LevelSelectScreen)
        {
            levelSelectScript.UpdateHighScoreTexts();
        }

        titleScreen.SetActive(screen == Screen.TitleScreen);
        levelSelectScreen.SetActive(screen == Screen.LevelSelectScreen);
        settingsScreen.SetActive(screen == Screen.SettingsScreen);
        exitModal.SetActive(false);
    }

    private void LoadLevel(string levelName)
    {
        if (!GlobalLevelInfo.validLevelNames.Contains(levelName))
        {
            Debug.LogWarning($"Level name not valid: {levelName}");
            return;
        }
        MusicPlayer.Instance.StopPlaying();
        GlobalLevelInfo.chosenLevelName = levelName;
        SceneManager.LoadScene("Level");
    }
}
