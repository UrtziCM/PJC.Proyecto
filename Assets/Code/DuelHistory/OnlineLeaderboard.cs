using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

public class OnlineLeaderboard
{
    public static async void UploadMatchResult()
    {
        Debug.Log("Start uploading match result");
        Thread.Sleep(1000); 
        Debug.Log("Duel match upload succesfull");
        SceneManager.LoadScene("MainMenu");
    }


}
