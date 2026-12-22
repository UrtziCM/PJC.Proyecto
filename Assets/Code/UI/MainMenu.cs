using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [SerializeField]
    MenuButton newGameButton;
    [SerializeField]
    MenuButton exitButton;
    [SerializeField]
    string newGameSceneName = "Level1";
    private void Start()
    {
        EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
    }
    private void OnEnable()
    {
        newGameButton.OnClicked += StartNewGame;
        exitButton.OnClicked += ExitGame;
    }
    private void OnDisable()
    {
        newGameButton.OnClicked -= StartNewGame;
        exitButton.OnClicked -= ExitGame;
    }
    private void OnApplicationFocus(bool focus)
    {
        if (focus)
        {
            EventSystem.current.SetSelectedGameObject(newGameButton.gameObject);
        }
    }
    void StartNewGame()
    {
        SceneManager.LoadScene(newGameSceneName);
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
