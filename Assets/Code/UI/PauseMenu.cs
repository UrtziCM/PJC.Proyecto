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

    
    public delegate bool PauseMenuAction(bool isPaused);
    public event PauseMenuAction OnPauseMenuOpened;
    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }
    private void OnEnable()
    {
        continueButton.OnClicked += ContinueGame;
        mainMenuButton.OnClicked += GoToMainMenu;
        exitButton.OnClicked += ExitGame;
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }
    private void OnDisable()
    {
        continueButton.OnClicked -= ContinueGame;
        mainMenuButton.OnClicked -= GoToMainMenu;
        exitButton.OnClicked -= ExitGame;
    }
    public void PauseGame(bool isPaused)
    {
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        OnPauseMenuOpened?.Invoke(isPaused);
        Time.timeScale = isPaused ? 0 : 1;
        this.gameObject.SetActive(isPaused);
    }
    void ContinueGame()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
        OnPauseMenuOpened?.Invoke(false);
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
