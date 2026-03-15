using UnityEngine;
using UnityEngine.SceneManagement;

public class PersistentGameState : MonoBehaviour
{
    private static PersistentGameState _instance;

    public static PersistentGameState GetOrCreate()
    {
        if (_instance != null)
        {
            return _instance;
        }

        PersistentGameState existing = FindObjectOfType<PersistentGameState>();
        if (existing != null)
        {
            _instance = existing;
            return _instance;
        }

        GameObject go = new GameObject("PersistentGameState");
        _instance = go.AddComponent<PersistentGameState>();
        return _instance;
    }

    public PlayerInventory Inventory { get; private set; }

    public TorchPickup TorchItem { get; private set; }
    public bool TorchEquipped { get; private set; }

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);

        Inventory = GetComponent<PlayerInventory>();
        if (Inventory == null)
        {
            Inventory = gameObject.AddComponent<PlayerInventory>();
        }
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public void SetTorch(TorchPickup torch, bool equipped)
    {
        TorchItem = torch != null ? torch : TorchItem;
        TorchEquipped = equipped;

        if (TorchItem != null)
        {
            // Keep the torch object alive across scene loads.
            DontDestroyOnLoad(TorchItem.gameObject);
        }
    }

    public void RegisterPlayer(PlayerInteraction player)
    {
        if (player == null)
        {
            return;
        }

        if (Inventory != null)
        {
            player.SetInventory(Inventory);
        }

        if (TorchEquipped && TorchItem != null)
        {
            Transform socket = player.heldItemSocket != null ? player.heldItemSocket : player.transform;
            TorchItem.PickUp(socket);
            player.SetHeldTorchFromState(TorchItem);
        }
        else
        {
            player.SetHeldTorchFromState(null);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayerInteraction player = FindObjectOfType<PlayerInteraction>();
        RegisterPlayer(player);
    }
}
