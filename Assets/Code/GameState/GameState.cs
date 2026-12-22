using System;
using System.Threading.Tasks;
using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState instance;
    public int CurrentLevel { get; private set; }
    private RespawnStation[] spawns;

    private PlayerRespawn[] players = new PlayerRespawn[2];

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        spawns = new RespawnStation[10];
        spawns = FindObjectsByType<RespawnStation>(sortMode: FindObjectsSortMode.None);
    }

    public void AddPlayer(PlayerRespawn player)
    {
        Debug.Log(player.playerType);
        if (player.playerType == PlayerType.PLAYER_A)
        {
            players[0] = player;
        }
        else
        {
            players[1] = player;
        }
    }

    // Update is called once per frame
    public void Respawn(PlayerRespawn player)
    {
        RespawnStation rs = GetRespawn(player, CurrentLevel);
        if (rs != null)
            player.Respawn(rs.GetRespawnPosition());
    }

    public RespawnStation GetRespawn(PlayerRespawn player, int level)
    {
        foreach (RespawnStation spawner in FindObjectsByType<RespawnStation>(FindObjectsSortMode.None))
        {
            if (spawner.level == level && spawner.player == player.playerType)
            {
                return spawner;
            }
        }
        return null;
    }

    public void ChangeLevel(int level)
    {
        CurrentLevel = level;
    }

    public void DuelEnded(PlayerType winner)
    {
        if (winner == PlayerType.PLAYER_A)
            CurrentLevel--;
        else
            CurrentLevel++;
        if (Mathf.Abs(CurrentLevel) >= 3)
        {
            Win(winner);
            return;
        }
        RespawnAll();
        
    }

    private async void Win(PlayerType winner)
    {
        Debug.Log(winner + " won.");
        // Sync
        //OnlineLeaderboard.UploadMatchResult();
        // Async
        Task t = new Task(OnlineLeaderboard.UploadMatchResult);
        t.Start();
        
    }

    public void RespawnAll()
    {
        foreach (PlayerRespawn pr in players)
        {
            pr.Respawn(GetRespawn(pr, CurrentLevel).GetRespawnPosition());
        }
    }
}
