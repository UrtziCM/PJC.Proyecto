using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class RoomLoaderManager : MonoBehaviour
{
    [Header("Rooms (5,2,1,3,4)")]
    [SerializeField] AssetReferenceGameObject[] rooms;
    [SerializeField] Transform[] slots;
    //Nivel de profundidad a la que genera salas contiguas (0 ninguna, 1 las de al lado, 2 las dos contiguas etc...)
    [SerializeField] int range = 1;

    private const int MaxLevel = 2;

    private AsyncOperationHandle<GameObject>[] handles;
    private bool[] loaded;
    private int lastLevel = -99;

    void Awake()
    {
        handles = new AsyncOperationHandle<GameObject>[rooms.Length];
        loaded = new bool[rooms.Length];
    }

    void Update()
    {
        if (GameState.instance == null)
        {
            return;
        }

        int currentLevel = GameState.instance.CurrentLevel;

        if (currentLevel != lastLevel)
        {
            lastLevel = currentLevel;
            UpdateRooms(currentLevel);
        }
    }

    //Cargo las salas cntiguas y descargo el resto
    void UpdateRooms(int currentLevel)
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            int level = i - MaxLevel;
            int distance = Mathf.Abs(level - currentLevel);

            if (distance <= range && !loaded[i])
            {
                handles[i] = rooms[i].InstantiateAsync(slots[i].position, slots[i].rotation);
                loaded[i] = true;
            }
            else if (distance > range && loaded[i])
            {
                Addressables.ReleaseInstance(handles[i]);
                loaded[i] = false;
            }
        }
    }

    void OnDestroy()
    {
        for (int i = 0; i < rooms.Length; i++)
        {
            if (loaded[i])
            {
                Addressables.ReleaseInstance(handles[i]);
            }
        }
    }
}
