using UnityEngine;

public enum PlayerType {
    PLAYER_A,
    PLAYER_B
}

public class RespawnStation : MonoBehaviour
{
    [Range(-2,2), Tooltip("Player A fights toward +2 and Player B towards -2")]
    public int level;
    public PlayerType player;
    public Vector3 respawnOffset;
    [SerializeField]
    private Mesh debugMesh;
    public Vector3 GetRespawnPosition()
    {
        return transform.position + respawnOffset;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        Gizmos.color =(player == PlayerType.PLAYER_A)? Color.blue : Color.red;
        Gizmos.DrawWireMesh(debugMesh, GetRespawnPosition());
    }

#endif
}
