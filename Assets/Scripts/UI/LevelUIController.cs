using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelUIController : MonoBehaviour
{
    [SerializeField] private GameObject pauseModal;
    [SerializeField] private GameObject levelCompleteModal;

    private void OnEnable()
    {
        EventSystem.PauseEvent += ShowPauseModal;
        EventSystem.LevelCompleteEvent += ShowLevelCompleteModal;
    }

    private void OnDisable()
    {
        EventSystem.PauseEvent -= ShowPauseModal;
        EventSystem.LevelCompleteEvent -= ShowLevelCompleteModal;
    }

    private void ShowModal(GameObject modal)
    {
        pauseModal.SetActive(modal == pauseModal);
        levelCompleteModal.SetActive(modal == levelCompleteModal);
    }

    private void ShowPauseModal()
    {
        ShowModal(pauseModal);
    }

    private void ShowLevelCompleteModal()
    {
        ShowModal(levelCompleteModal);
    }

    public void HideModals()
    {
        ShowModal(null);
    }

    public void Unpause()
    {
        HideModals();
        Time.timeScale = 1f;
        GlobalLevelInfo.paused = false;
        EventSystem.InvokeUnpauseEvent();
    }

    public void GoToHomeScreen()
    {
        Time.timeScale = 1f; // in case we are going home from the pause menu
        HomeScreenController.startingScreen = HomeScreenController.Screen.LevelSelectScreen;
        SceneManager.LoadScene("HomeScreen");
    }
}
