using UnityEngine;
using System.Collections.Generic;

public class Ready : MonoBehaviour
{
    bool partidaIniciada = false;

    void Start()
    {
        Time.timeScale = 0;
    }   

    void Update()
    {
        if (!partidaIniciada && SpellSelect.jugadoresListos >= 2)
        {
            partidaIniciada = true;
            Debug.Log("Los dos jugadores están listos");
            Time.timeScale = 1;
            GameState.instance.RespawnAll();
        }
    }
}
