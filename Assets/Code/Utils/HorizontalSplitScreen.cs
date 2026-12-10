using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class HorizontalSplitScreen : MonoBehaviour
{
    PlayerInputManager playerManager;
    List<GameObject> players = new();

    private void Start()
    {
        playerManager = GetComponent<PlayerInputManager>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void OnPlayerJoined(PlayerInput player)
    {
        players.Add(player.gameObject);

        if (playerManager.playerCount == 2) 
            for (int i = 0; i < 2; i++)
            {
                
                Camera cam = players[i].GetComponentInChildren<Camera>();
                float yPos = (i == 0) ? 0.5f : 0f;
                cam.rect = new Rect(0f, yPos, 1f, 0.5f);
            }

    }

    public void OnPlayerLeft(PlayerInput player)
    {
        players.Remove(player.gameObject);

    }
}
