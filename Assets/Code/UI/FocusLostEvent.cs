using UnityEngine;

public class FocusLostEvent : MonoBehaviour
{
    private void OnApplicationFocus(bool focus)
    {
        FocusEvent(focus);
    }
    void FocusEvent(bool focus)
    {
        Time.timeScale = focus ? 1.0f : 0.0f;
    }

}
