using UnityEngine;

public class MenuButton : MonoBehaviour
{
    public delegate void ClickAction();
    public event ClickAction OnClicked;

    public void OnClick()
    {
        if (OnClicked != null)
        {
            OnClicked();
        }
    }
}
