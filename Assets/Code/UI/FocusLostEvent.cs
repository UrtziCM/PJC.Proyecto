using UnityEngine;

public class FocusLostEvent : MonoBehaviour
{
    public delegate void FocusLostAction(bool hasLostFocus);
    public event FocusLostAction FocusLost;
    PlayerInvokePauseMenu invokePauseMenu;
    //private void OnApplicationFocus(bool focus)
    //{
    //    FocusEvent(focus);
    //}
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        invokePauseMenu = GetComponent<PlayerInvokePauseMenu>();
        FocusLost += FocusEvent;
    }
    private void OnDisable()
    {
        FocusLost -= FocusEvent;
    }
    void FocusEvent(bool focus)
    {
        Debug.Log(invokePauseMenu);
        if (invokePauseMenu != null)
        {
            invokePauseMenu.GetPauseMenu().GetComponent<PauseMenu>().PauseGame(focus);
        }
        else 
        {
            invokePauseMenu = GetComponent<PlayerInvokePauseMenu>();
        }
    }

}
