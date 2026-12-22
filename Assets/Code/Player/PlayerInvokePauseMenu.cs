using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerInvokePauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;

    [SerializeField]
    GameObject playerCamera;
    bool isPaused = false;
    bool hasLostDevice = false; 
    DeviceHandler deviceHandler;


    private void Start()
    {
        pauseMenu.SetActive(false);
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened += OnPauseMenuOpened;
        deviceHandler = GetComponent<DeviceHandler>();
        deviceHandler.OnDeviceLostEvent += HasDeviceLost;
    }
    private void OnDestroy()
    {
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened -= OnPauseMenuOpened;
        deviceHandler.OnDeviceLostEvent -= HasDeviceLost;
        
    }
    public void OnPause()
    {
        if (isPaused) //Entrar es al quitar pausa
        {
            isPaused = false;
            pauseMenu.SetActive(false);
            Time.timeScale = 1;
        }
        else //Poner pausa
        {
            isPaused = true;
            pauseMenu.SetActive(true);
            Time.timeScale = 0;
        }
    }
    bool OnPauseMenuOpened(bool hasPaused)
    {
        isPaused = hasPaused;
        return isPaused;
    }
    void HasDeviceLost(bool _hasLostDevice)
    {
        //if (GameIsPaused) return;
        hasLostDevice = _hasLostDevice;
        isPaused = true;
        Time.timeScale = 0;
        pauseMenu.SetActive(isPaused);
    }
    public bool hasPaused()
    {
        return isPaused;
    }
    public GameObject GetPauseMenu()
    {
        return pauseMenu;
    }
}
