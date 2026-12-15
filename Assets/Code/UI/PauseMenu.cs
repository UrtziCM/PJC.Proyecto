using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
public class PauseMenu : MonoBehaviour
{
    [SerializeField]
    MenuButton continueButton;
    [SerializeField]
    MenuButton mainMenuButton;
    [SerializeField]
    MenuButton exitButton;

    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
    }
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
    void ContinueGame()
    {
        Time.timeScale = 1;
        gameObject.SetActive(false);
    }
    void GoToMainMenu()
    {
        //Time.timeScale = 1;
        //SceneManager.LoadScene("MainMenu");
    }
    void ExitGame()
    {
        Application.Quit();
    }
}
