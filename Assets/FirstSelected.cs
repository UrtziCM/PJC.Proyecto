using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class FirstSelected : MonoBehaviour
{
    public Button button;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //var eventSystem = EventSystem.current;

        button.Select();
    }
}
