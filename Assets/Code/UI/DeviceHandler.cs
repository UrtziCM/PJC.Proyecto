using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class DeviceHandler : MonoBehaviour
{
    [SerializeField]
    GameObject deviceHandler;
    public delegate void DeviceHandlerAction(bool hasLostDevice);
    public event DeviceHandlerAction OnDeviceLostEvent;
    void OnDeviceLost()
    {
        deviceHandler.SetActive(true);
        OnDeviceLostEvent?.Invoke(true);
    }
    void OnDeviceRegained()
    {
        deviceHandler.SetActive(false);
        OnDeviceLostEvent?.Invoke(false);
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deviceHandler = Instantiate(deviceHandler, Vector3.zero, Quaternion.identity);
    }
}
