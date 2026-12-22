using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    MenuButton continueButton;
    [SerializeField]
    MenuButton mainMenuButton;
    [SerializeField]
    MenuButton exitButton;
    [SerializeField]
    MultiplayerEventSystem multiplayerEventSystem;
    [SerializeField]
    PlayerInvokePauseMenu playerInvokePauseMenu;


    private void OnEnable()
    {
        continueButton.OnClicked += ContinueGame;
        mainMenuButton.OnClicked += GoToMainMenu;
        exitButton.OnClicked += ExitGame;
    }
    private void OnDisable()
    {
        continueButton.OnClicked -= ContinueGame;
        mainMenuButton.OnClicked -= GoToMainMenu;
        exitButton.OnClicked -= ExitGame;
    }
    public void PauseGame(bool isPaused)
    {
        multiplayerEventSystem.playerRoot = isPaused ? this.gameObject : null;
        multiplayerEventSystem.SetSelectedGameObject(isPaused ? continueButton.gameObject : null);
    }
    void ContinueGame()
    {
        PlayerInvokePauseMenu.hasGamePaused = false;
        playerInvokePauseMenu.SetPause(false);
    }
    void GoToMainMenu()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("MainMenu");
    }
    void ExitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
