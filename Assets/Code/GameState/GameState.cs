using UnityEngine;

public class GameState : MonoBehaviour
{
    public static GameState instance;
    public int CurrentLevel { get; private set; }
    private RespawnStation[] spawns;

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
    }

    // Update is called once per frame
    public void Respawn(PlayerRespawn player)
    {
        RespawnStation rs = GetRespawn(player, CurrentLevel);
        if (rs != null)
            player.Respawn(rs.GetRespawnPosition());
    }

    private RespawnStation GetRespawn(PlayerRespawn player, int level)
    {
        foreach (RespawnStation spawner in spawns)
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
}
