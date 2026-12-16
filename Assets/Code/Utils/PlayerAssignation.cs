using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerAssignation : MonoBehaviour
{
    private PlayerInputManager pim;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        pim = GetComponent<PlayerInputManager>();
    }
    public void OnJoin(PlayerInput pi)
    {
        PlayerRespawn playerRespawn = pi.GetComponent<PlayerRespawn>();
        playerRespawn.playerType = (pim.playerCount == 1) ? Respawn.PLAYER_A : Respawn.PLAYER_B;
        pi.gameObject.layer = (playerRespawn.playerType == Respawn.PLAYER_A) ? LayerMask.NameToLayer("Player1") : LayerMask.NameToLayer("Player2");
        pi.camera.cullingMask = ~((pi.GetComponent<PlayerRespawn>().playerType == Respawn.PLAYER_A) ? LayerMask.GetMask("Player1") : LayerMask.GetMask("Player2"));
    }
    public void OnLeft(PlayerInput pi)
    {

    }
}
