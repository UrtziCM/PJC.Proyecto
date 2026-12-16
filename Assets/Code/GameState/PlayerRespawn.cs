using UnityEngine;

public class PlayerRespawn : MonoBehaviour
{
    public Respawn playerType;
    private float timeToRespawn;

    public void Respawn(Vector3 pos)
    {
        RespawnStation station = GameState.instance.GetRespawn(this, GameState.instance.CurrentLevel);

        // TODO: Open Respawn menu
        // Move player
        // allow input?
        GetComponent<PlayerMovement>().Respawn(station.GetRespawnPosition());
        // Remove ragdoll
        GetComponent<PlayerAnimation>().SetRagdoll(false);
        

    }
}
