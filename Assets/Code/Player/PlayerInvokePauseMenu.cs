using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInvokePauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;
    [SerializeField]
    private GameObject eventSystem;
    bool isPaused = false;
    private void Start()
    {
        Instantiate(eventSystem, Vector3.zero, Quaternion.identity);
        pauseMenu = Instantiate(pauseMenu, Vector3.zero, Quaternion.identity);
        pauseMenu.SetActive(false);
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened += OnPauseMenuOpened;
    }
    private void OnDisable()
    {
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened -= OnPauseMenuOpened;
    }
    void OnPause(InputValue value)
    {
        isPaused = value.Get<float>() > 0 && !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
        pauseMenu.SetActive(isPaused);
    }
    bool OnPauseMenuOpened(bool hasPaused)
    {
        isPaused = hasPaused;
        return isPaused;
    }
}
