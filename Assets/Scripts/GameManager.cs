using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public enum MenuState
    {
        None,
        PauseMenu,
        Settings,
        QuitConfirmation,
        ReturnToMenuConfirmation,
        GameOver
    }

    [Header("UI Panels and Menus")]
    public GameObject gamePauseMenu;
    public GameObject gameSettingsMenu;
    public GameObject gameOverPanel;
    public GameObject quitGamePanel;
    public GameObject gameReturnToMenuPanel;
    public GameObject pauseButton;

    private MenuState currentMenuState = MenuState.None;
    private MenuState previousMenuState = MenuState.None;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SwitchMenuState(MenuState.None);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SwitchMenuState(MenuState newState)
    {
        gamePauseMenu.SetActive(false);
        gameSettingsMenu.SetActive(false);
        gameOverPanel.SetActive(false);
        quitGamePanel.SetActive(false);
        gameReturnToMenuPanel.SetActive(false);
        if (pauseButton != null) pauseButton.SetActive(false);

        if (currentMenuState == MenuState.PauseMenu || currentMenuState == MenuState.GameOver)
        {
            previousMenuState = currentMenuState;
        }

        currentMenuState = newState;

        switch (currentMenuState)
        {
            case MenuState.None:
                if (pauseButton != null) pauseButton.SetActive(true);
                Time.timeScale = 1f;
                previousMenuState = MenuState.None;
                break;

            case MenuState.PauseMenu:
                if (pauseButton != null) pauseButton.SetActive(true);
                gamePauseMenu.SetActive(true);
                Time.timeScale = 0f;
                break;

            case MenuState.Settings:
                gameSettingsMenu.SetActive(true);
                break;

            case MenuState.GameOver:
                gameOverPanel.SetActive(true);
                Time.timeScale = 0f;
                break;

            case MenuState.QuitConfirmation:
                quitGamePanel.SetActive(true);
                break;

            case MenuState.ReturnToMenuConfirmation:
                gameReturnToMenuPanel.SetActive(true);
                break;
        }
    }

    public void Resume()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.buttonPress != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonPress);
        }
            
        SwitchMenuState(MenuState.None);
    }

    void Pause() => SwitchMenuState(MenuState.PauseMenu);

    public void CloseSubMenu()
    {
        if (previousMenuState == MenuState.None) SwitchMenuState(MenuState.PauseMenu);
        else SwitchMenuState(previousMenuState);
    }

    public void OnPauseButtonPressed()
    {
        if (currentMenuState == MenuState.GameOver) return;

        if (currentMenuState == MenuState.None)
        {
            Pause();
        }
        else if (currentMenuState == MenuState.PauseMenu)
        {
            Resume();
        }
        else
        {
            CloseSubMenu();
        }
    }

    public void ShowGameOver()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.gameOverSound != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.gameOverSound);
        }
            
        SwitchMenuState(MenuState.GameOver);
    }

    

    public void OpenSettings() => SwitchMenuState(MenuState.Settings);
    public void CloseSettings() => CloseSubMenu();
    public void OpenReturnToMenuPanel() => SwitchMenuState(MenuState.ReturnToMenuConfirmation);
    public void CloseReturnToMenuPanel() => CloseSubMenu();
    public void OpenQuitConfirmation() => SwitchMenuState(MenuState.QuitConfirmation);
    public void CloseQuitConfirmation() => CloseSubMenu();

    public void RestartLevel()
    {
        PlayTransitionAudio();
        Time.timeScale = 1f;
        Instance = null;

        if (ScoreTimeManager.Instance != null) Destroy(ScoreTimeManager.Instance.gameObject);

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMainMenu()
    {
        PlayTransitionAudio();
        Time.timeScale = 1f;
        Instance = null;

        if (AudioManager.Instance != null && AudioManager.Instance.mainMenuMusic != null)
        {
            AudioManager.Instance.TransitionToMusic(AudioManager.Instance.mainMenuMusic, 0.75f);
        }

        SceneManager.LoadScene("MainMenuScene");
    }

    private void PlayTransitionAudio()
    {
        if (AudioManager.Instance != null && AudioManager.Instance.buttonPress != null)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.buttonPress);
        }
    }

    public void SaveToDisk() => PlayerPrefs.Save();
    public void QuitGame() { PlayTransitionAudio(); Application.Quit(); }

    internal static object GetActiveScene()
    {
        throw new NotImplementedException();
    }
}
