using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.Rendering.DebugUI;

public class PlayerInvokePauseMenu : MonoBehaviour
{
    [SerializeField]
    private GameObject pauseMenu;
    [SerializeField]
    private GameObject eventSystem;
    bool isPaused = false;
    bool hasLostDevice = false;
    DeviceHandler deviceHandler;
    private void Start()
    {
        Instantiate(eventSystem, Vector3.zero, Quaternion.identity);
        pauseMenu = Instantiate(pauseMenu, Vector3.zero, Quaternion.identity);
        pauseMenu.SetActive(false);
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened += OnPauseMenuOpened;
        deviceHandler = GetComponent<DeviceHandler>();
        deviceHandler.OnDeviceLostEvent += HasDeviceLost;
    }
    private void OnDisable()
    {
        pauseMenu.GetComponent<PauseMenu>().OnPauseMenuOpened -= OnPauseMenuOpened;
        deviceHandler.OnDeviceLostEvent -= HasDeviceLost;
    }
    void OnPause(InputValue value)
    {
        if (!hasLostDevice)
        {
            isPaused = value.Get<float>() > 0 && !isPaused;
            Time.timeScale = isPaused ? 0 : 1;
            pauseMenu.SetActive(isPaused);
        }
    }
    bool OnPauseMenuOpened(bool hasPaused)
    {
        isPaused = hasPaused;
        return isPaused;
    }
    void HasDeviceLost(bool _hasLostDevice)
    {
        hasLostDevice = _hasLostDevice;
        isPaused = true;
        Time.timeScale = 0;
        pauseMenu.SetActive(isPaused);
    }
    public GameObject GetPauseMenu()
    {
        return pauseMenu;
    }
}
