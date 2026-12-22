using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XInput;

public class DeviceHandler : MonoBehaviour
{
    [SerializeField]
    GameObject deviceHandler;
    public static bool hasTimeStopped = false;
    public bool hasLostDevice = false;
    private void Start()
    {
        deviceHandler.SetActive(false);
    }
    public void OnDeviceLost()
    {
        deviceHandler.SetActive(true);
        if (!hasTimeStopped)
        {
            hasTimeStopped = true;
            Time.timeScale = 0.0f;
        }
        //OnDeviceLostEvent?.Invoke(true);
    }
    public void OnDeviceRegained()
    {
        deviceHandler.SetActive(false);
        int numDevicesConnected = 0;
        foreach (var device in InputSystem.devices)
        {
            if (device is Gamepad)
            {
                numDevicesConnected++;
            }
        }
        if (numDevicesConnected == 2)
        {
            hasTimeStopped = false;
            Time.timeScale = 1.0f;
        }
        //OnDeviceLostEvent?.Invoke(false);
    }
}
