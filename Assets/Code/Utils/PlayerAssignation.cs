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
    public void OnPlayerJoined(PlayerInput pi)
    {
        Debug.Log("Player joined");
        PlayerRespawn playerRespawn = pi.GetComponent<PlayerRespawn>();
        playerRespawn.InitializeCameraLayer((pim.playerCount == 1) ? PlayerType.PLAYER_A : PlayerType.PLAYER_B, pi.camera);
    }
    public void OnPlayerLeft(PlayerInput pi)
    {

    }
}
