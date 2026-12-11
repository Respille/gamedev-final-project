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
    [SerializeField] private AudioMixer audioMixer;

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

    public void SetBrightness(float brightness)
    {
        PersistentGlobalVolume.SetBrightness(brightness);
        PlayerPrefs.SetFloat("Brightness", brightness);
    }

    public void SetVolume(float volume)
    {
        if (volume == 0)
        {
            volume = 0.0001f;
        }
        else
        {
            volume /= 100;
        }
        audioMixer.SetFloat("MasterVolume", Mathf.Log10(volume) * 20);
        PlayerPrefs.SetFloat("Volume", volume);
    }

    private void Start()
    {
        ChangeScreenTo(startingScreen);
        MusicPlayer.Instance.PlayLoop("Menu Music");
    }

    private void ChangeScreenTo(Screen screen)
    {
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
