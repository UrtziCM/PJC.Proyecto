using UnityEngine;
using UnityEngine.InputSystem.UI;

public class PlayerInvokePauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;

    [SerializeField]
    GameObject playerCamera;
    [SerializeField]
    MultiplayerEventSystem multiplayerEventSystem;
    bool isPaused = false;
    public static bool hasGamePaused = false;

    private void Start()
    {
        pauseMenu.SetActive(false);
    }
    public void OnPause()
    {
        if (!hasGamePaused)
        {
            hasGamePaused = true;
            if (isPaused)
            {
                isPaused = false;
                pauseMenu.SetActive(false);
                Time.timeScale = 1;
                pauseMenu.GetComponent<PauseMenu>().PauseGame(false);
            }
            else
            {
                isPaused = true;
                pauseMenu.SetActive(true);
                Time.timeScale = 0;
                pauseMenu.GetComponent<PauseMenu>().PauseGame(true);
            }
        }
        else 
        {
            return;
        }
        //true para quitar pausa, false para pausar
    }
    public void SetPause(bool _isPaused)
    {
        isPaused = false;
        pauseMenu.SetActive(false);
        Time.timeScale = 1;
        pauseMenu.GetComponent<PauseMenu>().PauseGame(_isPaused);
    }
    public GameObject GetPauseMenu()
    {
        return pauseMenu;
    }
}
