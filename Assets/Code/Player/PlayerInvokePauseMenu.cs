using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInvokePauseMenu : MonoBehaviour
{
    [SerializeField]
    private PauseMenu pauseMenu;
    bool isPaused = false;
    void OnPause(InputValue value)
    {
        isPaused = value.Get<float>() > 0 && !isPaused;
        Time.timeScale = isPaused ? 0 : 1;
        pauseMenu.gameObject.SetActive(isPaused);
    }
}
