using UnityEngine;
using static UnityEditor.Experimental.GraphView.GraphView;

public class PlayerRespawn : MonoBehaviour
{
    public PlayerType playerType { get; private set; }
    private float timeToRespawn;

    public void InitializeCameraLayer(PlayerType playerType, Camera cam)
    {
        this.playerType = playerType;
        foreach (SkinnedMeshRenderer smr in transform.GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            smr.gameObject.layer = (playerType == PlayerType.PLAYER_A) ? LayerMask.NameToLayer("Player1") : LayerMask.NameToLayer("Player2");
        }
        cam.cullingMask = ~((playerType == PlayerType.PLAYER_A) ? LayerMask.GetMask("Player1") : LayerMask.GetMask("Player2"));
        Debug.Log(cam.cullingMask);
    }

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
