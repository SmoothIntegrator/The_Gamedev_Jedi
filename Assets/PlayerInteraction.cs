using UnityEngine;

public class PlayerInteraction : MonoBehaviour
{
    [Header("Interaction")]
    public float interactRange = 3f;
    public string inspectableTag = "Interactable";
    public string doorTag = "PasswordDoor";
    public KeyCode inventoryKey = KeyCode.Tab;

    [Header("Inspection")]
    public Vector3 inspectionRotationOffset = new Vector3(90f, 0f, 0f);
    public float inspectDistance = 0.7f;
    public float inspectScaleMultiplier = 1.4f;

    [Header("Inspect View Look")]
    [Range(0.5f, 1.1f)] public float inspectImageBrightness = 0.9f;
    [Range(0f, 1f)] public float inspectImageFrameAlpha = 0.65f;
    [Range(0f, 1f)] public float inspectImageShadowAlpha = 0.22f;
    [Header("Inventory UI")]
    public float inventoryThumbSize = 120f;
    public float inventoryThumbPadding = 14f;


    [Header("Held Items")]
    public Transform heldItemSocket;
    [Header("Debug")]
    public bool debugInteractionLogs = false;


    [Header("References")]
    public DialogueManager dialogueManager;
    public MonoBehaviour playerMovementScript;

    private enum Mode
    {
        World,
        Inspecting,
        Inventory
    }

    private Mode _mode;
    private Camera _camera;
    private PlayerInventory _inventory;

    // World inspection state
    private GameObject _inspectedObject;
    private InspectableItem _currentInspectable;
    private Transform _originalParent;
    private Vector3 _originalPosition;
    private Quaternion _originalRotation;
    private Vector3 _originalScale;

    // Inventory inspection state
    private bool _inspectingInventoryItem;
    private InventoryItemEntry _inspectedInventoryEntry;

    // Shared inspect UI state
    private bool _textOpen;
    private Vector2 _textScroll;

    // Inventory state
    private Vector2 _inventoryGridScroll;

    // Held items
    private TorchPickup _heldTorch;


    // UI feedback
    private string _toastMessage;
    private float _toastUntil;
    private bool _hasHeardBrutus;

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        if (_camera == null)
        {
            _camera = Camera.main;
        }

        if (playerMovementScript == null)
        {
            playerMovementScript = GetComponentInParent<PlayerMovement>();
        }

        PersistentGameState state = PersistentGameState.GetOrCreate();
        _inventory = state.Inventory;
        state.RegisterPlayer(this);

        _mode = Mode.World;
    }

    private void Update()
    {
        if (_mode == Mode.Inspecting)
        {
            HandleInspectInput();
            return;
        }

        if (_mode == Mode.Inventory)
        {
            HandleInventoryInput();
            return;
        }

        if (Input.GetKeyDown(KeyCode.F) && _heldTorch != null && _heldTorch.IsHeld)
        {
            StashHeldTorch();
            return;
        }

        if (Input.GetKeyDown(inventoryKey))
        {
            OpenInventory();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            TryUseTarget();
            return;
        }

    }

    private void HandleInspectInput()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            if (_inspectingInventoryItem)
            {
                ReturnToInventory();
            }
            else
            {
                PutItemBackDown();
                OpenInventory();
            }
            return;
        }

        // In inventory-inspect mode, E equips usable items (torch for now).
        if (_inspectedInventoryEntry != null && Input.GetKeyDown(KeyCode.E))
        {
            if (debugInteractionLogs)
            {
                string name = _inspectedInventoryEntry != null ? _inspectedInventoryEntry.displayName : "(null)";
                Debug.Log($"[Inventory Inspect] E pressed. Trying to equip: {name}");
            }

            if (TryEquipInspectedInventoryItem())
            {
                return;
            }
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.Q))
        {
            if (_inspectingInventoryItem)
            {
                ReturnToInventory();
            }
            else
            {
                PutItemBackDown();
            }
            return;
        }

        if (!_inspectingInventoryItem && Input.GetKeyDown(KeyCode.F))
        {
            StashCurrentItem();
            return;
        }

        // LMB toggles readable text, when available.
        if (Input.GetMouseButtonDown(0) && CanToggleText())
        {
            _textOpen = !_textOpen;
        }
    }


    private void HandleInventoryInput()
    {
        if (Input.GetKeyDown(inventoryKey) || Input.GetKeyDown(KeyCode.Escape))
        {
            CloseInventory();
        }
    }

    private void TryUseTarget()
    {
        if (!TryGetLookTarget(out RaycastHit hit))
        {
            return;
        }

        // Toggles the door on Right-Click
        if (hit.collider.gameObject.name == "Canvas_4" || hit.collider.gameObject.name == "Frame_4")
        {
            SecretDoor door = FindObjectOfType<SecretDoor>();
            if (door != null)
            {
                door.ToggleDoor();
            }
            return;
        }

        DoorLock doorLock = hit.collider.GetComponentInParent<DoorLock>();
        if (doorLock != null)
        {
            doorLock.OpenDoorUI();
            return;
        }
        SecretDoor secretDoor = hit.collider.GetComponentInParent<SecretDoor>();
        if (secretDoor != null)
        {
            secretDoor.ToggleDoor();
            return;
        }
        TorchPickup torch = hit.collider.GetComponentInParent<TorchPickup>();
        if (torch != null && !torch.IsHeld)
        {
            Transform socket = heldItemSocket != null ? heldItemSocket : transform;
            torch.PickUp(socket);
            _heldTorch = torch;
            PersistentGameState.GetOrCreate().SetTorch(torch, true);
            return;
        }


        if (!hit.collider.CompareTag(inspectableTag))
        {
            return;
        }

        StartWorldInspection(hit.collider.gameObject);
    }

    private void TryOpenDoor()
    {
        if (!TryGetLookTarget(out RaycastHit hit))
        {
            return;
        }

        DoorLock doorLock = hit.collider.GetComponentInParent<DoorLock>();
        if (doorLock != null)
        {
            doorLock.OpenDoorUI();
        }
    }

    private bool TryGetLookTarget(out RaycastHit hit)
    {
        Ray ray = _camera != null
            ? _camera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f))
            : new Ray(transform.position, transform.forward);

        return Physics.Raycast(ray, out hit, interactRange);
    }

    private void StartWorldInspection(GameObject target)
    {
        _inspectedObject = target;
        _currentInspectable = target.GetComponentInParent<InspectableItem>();
        _originalParent = target.transform.parent;
        _originalPosition = target.transform.position;
        _originalRotation = target.transform.rotation;
        _originalScale = target.transform.localScale;

        _inspectingInventoryItem = false;
        _inspectedInventoryEntry = null;

        _textOpen = false;
        _textScroll = Vector2.zero;

        bool imageOnly = _currentInspectable != null && _currentInspectable.inspectionImage != null;
        if (!imageOnly)
        {
            ShowInspectableObject(target);
        }

        _mode = Mode.Inspecting;
        SetPlayerControlEnabled(false);
        SetCursorVisible(true);

        if (!_hasHeardBrutus && dialogueManager != null)
        {
            dialogueManager.ShowDialogue(
                "BRUTUS",
                "Welcome to your trial, Jay Cee. I am Brutus, your guide through the dark. You are entombed within these walls, and no amount of force will grant you passage. You must conquer the room with your intellect. Heed my warning: meaning is born at the center and flows to the edge. There is a painting to the right of the door. I have always found it... rather interesting. Take a moment to look at it before we leave.",
                15f);
            _hasHeardBrutus = true;
        }
    }

    private void StartInventoryInspection(InventoryItemEntry entry)
    {
        _inspectedObject = null;
        _currentInspectable = null;
        _originalParent = null;

        _inspectingInventoryItem = true;
        _inspectedInventoryEntry = entry;

        _textOpen = false;
        _textScroll = Vector2.zero;

        _mode = Mode.Inspecting;
        // We are already frozen/visible in inventory, but keep it consistent.
        SetPlayerControlEnabled(false);
        SetCursorVisible(true);
    }

    private void ShowInspectableObject(GameObject target)
    {
        float targetDistance = inspectDistance;
        float targetScaleMultiplier = inspectScaleMultiplier;
        Vector3 targetRotationOffset = inspectionRotationOffset;

        if (_currentInspectable != null)
        {
            if (_currentInspectable.inspectDistanceOverride > 0f)
            {
                targetDistance = _currentInspectable.inspectDistanceOverride;
            }

            if (_currentInspectable.inspectScaleMultiplierOverride > 0f)
            {
                targetScaleMultiplier = _currentInspectable.inspectScaleMultiplierOverride;
            }

            if (_currentInspectable.HasRotationOverride())
            {
                targetRotationOffset = _currentInspectable.inspectionRotationOffsetOverride;
            }
        }

        target.transform.SetParent(_camera != null ? _camera.transform : transform);
        target.transform.localPosition = new Vector3(0f, 0f, targetDistance);
        target.transform.localRotation = Quaternion.Euler(targetRotationOffset);
        target.transform.localScale = _originalScale * targetScaleMultiplier;
    }

    private void PutItemBackDown()
    {
        if (_inspectedObject == null)
        {
            ExitInspectionToWorld();
            return;
        }

        bool imageOnly = _currentInspectable != null && _currentInspectable.inspectionImage != null;
        if (!imageOnly)
        {
            _inspectedObject.transform.SetParent(_originalParent);
            _inspectedObject.transform.position = _originalPosition;
            _inspectedObject.transform.rotation = _originalRotation;
            _inspectedObject.transform.localScale = _originalScale;
        }

        ExitInspectionToWorld();
    }

    private void ReturnToInventory()
    {
        _inspectingInventoryItem = false;
        _inspectedInventoryEntry = null;
        _textOpen = false;
        _textScroll = Vector2.zero;
        _mode = Mode.Inventory;
        SetPlayerControlEnabled(false);
        SetCursorVisible(true);
    }

    private void ExitInspectionToWorld()
    {
        _inspectedObject = null;
        _currentInspectable = null;
        _originalParent = null;

        _inspectingInventoryItem = false;
        _inspectedInventoryEntry = null;

        _textOpen = false;
        _textScroll = Vector2.zero;

        _mode = Mode.World;
        SetPlayerControlEnabled(true);
        SetCursorVisible(false);
    }

    private void StashCurrentItem()
    {
        if (_inspectedObject == null)
        {
            ExitInspectionToWorld();
            return;
        }

        string itemId = _inspectedObject.scene.name + ":" + _inspectedObject.name;
        bool stored = _inventory.Store(itemId, _inspectedObject, _currentInspectable);

        if (stored)
        {
            bool imageOnly = _currentInspectable != null && _currentInspectable.inspectionImage != null;
            if (!imageOnly)
            {
                _inspectedObject.transform.SetParent(null);
            }

            _inspectedObject.SetActive(false);
        }

        ExitInspectionToWorld();
    }


    private void StashHeldTorch()
    {
        if (_heldTorch == null)
        {
            return;
        }

        GameObject torchObject = _heldTorch.gameObject;
        InspectableItem inspectable = torchObject.GetComponentInParent<InspectableItem>();
        string itemId = torchObject.scene.name + ":" + torchObject.name;

        // Ensure the torch exists in inventory, but always put it away from the player.
        if (_inventory != null)
        {
            _inventory.StoreOrUpdate(itemId, torchObject, inspectable);
        }

        _heldTorch.PutAway();
        _heldTorch = null;
        torchObject.SetActive(false);
        PersistentGameState.GetOrCreate().SetTorch(null, false);

        if (debugInteractionLogs)
        {
            Debug.Log("[World] Torch stashed.");
        }
    }


    private bool TryEquipInspectedInventoryItem()
    {
        if (_inspectedInventoryEntry == null || _inspectedInventoryEntry.sourceObject == null)
        {
            if (debugInteractionLogs)
            {
                Debug.Log("[Inventory Inspect] Equip failed: inspected entry or sourceObject is null.");
            }
            return false;
        }

        TorchPickup torch = _inspectedInventoryEntry.sourceObject.GetComponentInParent<TorchPickup>();
        if (torch == null)
        {
            torch = _inspectedInventoryEntry.sourceObject.GetComponentInChildren<TorchPickup>(true);
        }
        if (torch == null)
        {
            if (debugInteractionLogs)
            {
                Debug.Log("[Inventory Inspect] Equip failed: item is not a TorchPickup.");
            }
            return false;
        }

        // If already held, do nothing (prevents weird re-parent loops).
        if (torch.IsHeld)
        {
            if (debugInteractionLogs)
            {
                Debug.Log("[Inventory Inspect] Equip skipped: torch is already held.");
            }
            return false;
        }

        _inspectedInventoryEntry.sourceObject.SetActive(true);
        Transform socket = heldItemSocket != null ? heldItemSocket : transform;
        torch.PickUp(socket);
            _heldTorch = torch;
            PersistentGameState.GetOrCreate().SetTorch(torch, true);

        if (debugInteractionLogs)
        {
            Debug.Log("[Inventory Inspect] Equipped torch.");
        }

        ExitInspectionToWorld();
        return true;
    }

    private void OpenInventory()
    {
        _mode = Mode.Inventory;
        _textOpen = false;
        _textScroll = Vector2.zero;
        SetPlayerControlEnabled(false);
        SetCursorVisible(true);
    }

    private void CloseInventory()
    {
        _mode = Mode.World;
        SetPlayerControlEnabled(true);
        SetCursorVisible(false);
    }

    private void SetPlayerControlEnabled(bool isEnabled)
    {
        if (playerMovementScript != null)
        {
            playerMovementScript.enabled = isEnabled;
        }
    }

    private static void SetCursorVisible(bool isVisible)
    {
        Cursor.lockState = isVisible ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = isVisible;
    }

    public void SetInventory(PlayerInventory inventory)
    {
        if (inventory != null)
        {
            _inventory = inventory;
        }
    }

    public void SetHeldTorchFromState(TorchPickup torch)
    {
        _heldTorch = torch;
    }
    private void OnGUI()
    {
        if (_mode == Mode.World)
        {
            DrawWorldPrompt();
            return;
        }

        if (_mode == Mode.Inspecting)
        {
            DrawInspectOverlay();
            return;
        }

        if (_mode == Mode.Inventory)
        {
            DrawInventoryOverlay();
        }
    }
    private void DrawWorldPrompt()
    {
        if (!TryGetLookTarget(out RaycastHit hit))
        {
            return;
        }

        string prompt = null;

        TorchPickup torch = hit.collider.GetComponentInParent<TorchPickup>();
        if (torch != null && !torch.IsHeld)
        {
            prompt = "Press E to pick up";
        }
        else if (hit.collider.CompareTag(inspectableTag))
        {
            prompt = "Press E to inspect";
        }
        else if (hit.collider.GetComponentInParent<DoorLock>() != null)
        {
            prompt = "Press E to use keypad";
        }
        else if (hit.collider.GetComponentInParent<SecretDoor>() != null)
        {
            prompt = "Press E to open door";
        }

        if (string.IsNullOrEmpty(prompt))
        {
            return;
        }

        GUI.Box(new Rect((Screen.width * 0.5f) - 185f, Screen.height - 90f, 370f, 30f), prompt + "    Tab: Inventory");
    }


    private bool CanToggleText()
    {
        if (_inspectingInventoryItem)
        {
            return _inspectedInventoryEntry != null
                && _inspectedInventoryEntry.inspectionImage != null
                && _inspectedInventoryEntry.HasReadableText();
        }

        return _currentInspectable != null
            && _currentInspectable.inspectionImage != null
            && _currentInspectable.HasReadableText();
    }

    private void DrawInspectOverlay()
    {
        DrawDimBackground(0.82f);

        string title;
        Texture2D image;
        string text;

        if (_inspectingInventoryItem && _inspectedInventoryEntry != null)
        {
            title = _inspectedInventoryEntry.displayName;
            image = _inspectedInventoryEntry.inspectionImage;
            text = _inspectedInventoryEntry.readableText;
        }
        else
        {
            title = _currentInspectable != null
                ? _currentInspectable.GetDisplayName()
                : (_inspectedObject != null ? _inspectedObject.name.Replace('_', ' ') : "Item");

            image = _currentInspectable != null ? _currentInspectable.inspectionImage : null;
            text = _currentInspectable != null ? _currentInspectable.readableText : string.Empty;
        }

        string instructions = _inspectingInventoryItem
            ? "Q / Esc: Back    Tab: Inventory"
            : "F: Stash    Q / Esc: Put down    Tab: Inventory";

        if (_inspectingInventoryItem && _inspectedInventoryEntry != null && _inspectedInventoryEntry.sourceObject != null)
        {
            if ((_inspectedInventoryEntry.sourceObject.GetComponentInParent<TorchPickup>() != null || _inspectedInventoryEntry.sourceObject.GetComponentInChildren<TorchPickup>(true) != null))
            {
                instructions += "    E: Use";
            }
        }

        if (image != null && !string.IsNullOrWhiteSpace(text))
        {
            instructions += "    LMB: Toggle text";
        }

        GUI.Box(new Rect(24f, 24f, 860f, 96f), title + "\n\n" + instructions);

        if (image != null)
        {
            Rect bounds = _textOpen
                ? new Rect(44f, 150f, Screen.width * 0.30f, Screen.height * 0.62f)
                : new Rect(
                    (Screen.width * 0.18f),
                    (Screen.height * 0.14f),
                    Screen.width * 0.64f,
                    Screen.height * 0.78f);

            Rect imageRect = FitTextureRect(image, bounds);
            Rect frameRect = new Rect(imageRect.x - 10f, imageRect.y - 10f, imageRect.width + 20f, imageRect.height + 20f);

            Color previousColor = GUI.color;
            // Subtle drop shadow to separate the image from the dimmed background.
            if (inspectImageShadowAlpha > 0f)
            {
                GUI.color = new Color(0f, 0f, 0f, inspectImageShadowAlpha);
                GUI.DrawTexture(new Rect(frameRect.x + 6f, frameRect.y + 8f, frameRect.width, frameRect.height), Texture2D.whiteTexture);
            }

            // Dark frame (avoid bright default GUI.Box which can look like backlight).
            GUI.color = new Color(0f, 0f, 0f, inspectImageFrameAlpha);
            GUI.DrawTexture(frameRect, Texture2D.whiteTexture);

            // Slight brightness reduction improves legibility for ï¿½paperï¿½ textures.
            float b = Mathf.Clamp(inspectImageBrightness, 0.01f, 2f);
            GUI.color = new Color(b, b, b, 1f);
            GUI.DrawTexture(imageRect, image, ScaleMode.ScaleToFit, true);
            GUI.color = previousColor;

            if (_textOpen && !string.IsNullOrWhiteSpace(text))
            {
                DrawTextPanel(new Rect(Screen.width * 0.48f, 140f, Screen.width * 0.42f, Screen.height - 220f), text, ref _textScroll);
            }
        }
        else if (!string.IsNullOrWhiteSpace(text))
        {
            DrawTextPanel(new Rect(Screen.width * 0.18f, 140f, Screen.width * 0.64f, Screen.height - 220f), text, ref _textScroll);
        }

    }

    private void DrawInventoryOverlay()
    {
        DrawDimBackground(0.86f);

        Rect frame = new Rect(32f, 24f, Screen.width - 64f, Screen.height - 48f);
        GUI.Box(frame, "Inventory");
        GUI.Label(new Rect(frame.x + 24f, frame.y + 30f, 700f, 26f), "Tab / Esc: Close    Click a thumbnail to inspect");

        Rect gridRect = new Rect(frame.x + 20f, frame.y + 70f, frame.width - 40f, frame.height - 110f);
        GUI.Box(gridRect, "");

        DrawInventoryThumbnailGrid(new Rect(gridRect.x + 12f, gridRect.y + 12f, gridRect.width - 24f, gridRect.height - 24f));
    }

    private void DrawInventoryThumbnailGrid(Rect rect)
    {
        int count = _inventory != null ? _inventory.Count : 0;
        if (count <= 0)
        {
            GUI.Label(new Rect(rect.x, rect.y, rect.width, 30f), "Inventory is empty.");
            return;
        }

        float cell = Mathf.Max(64f, inventoryThumbSize);
        float pad = Mathf.Max(6f, inventoryThumbPadding);

        int columns = Mathf.Max(1, Mathf.FloorToInt((rect.width + pad) / (cell + pad)));
        int rows = Mathf.CeilToInt(count / (float)columns);

        float contentHeight = rows * (cell + pad) + pad;
        Rect contentRect = new Rect(0f, 0f, rect.width - 20f, contentHeight);

        _inventoryGridScroll = GUI.BeginScrollView(rect, _inventoryGridScroll, contentRect);

        int index = 0;
        for (int r = 0; r < rows; r++)
        {
            for (int c = 0; c < columns; c++)
            {
                if (index >= count)
                {
                    break;
                }

                InventoryItemEntry item = _inventory.GetItem(index);
                Rect cellRect = new Rect(pad + c * (cell + pad), pad + r * (cell + pad), cell, cell);

                // Frame
                GUI.Box(cellRect, GUIContent.none);

                // Thumbnail
                if (item != null && item.inspectionImage != null)
                {
                    Rect thumbRect = FitTextureRect(item.inspectionImage, new Rect(cellRect.x + 6f, cellRect.y + 6f, cellRect.width - 12f, cellRect.height - 12f));
                    GUI.DrawTexture(thumbRect, item.inspectionImage, ScaleMode.ScaleToFit, true);
                }
                else
                {
                    GUI.Label(new Rect(cellRect.x + 8f, cellRect.y + (cellRect.height * 0.5f) - 10f, cellRect.width - 16f, 20f), "(no image)");
                }

                // Click overlay
                // Click hotspot
                if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && cellRect.Contains(Event.current.mousePosition))
                {
                    StartInventoryInspection(item);
                    Event.current.Use();
                }

                index++;
            }
        }

        GUI.EndScrollView();
    }

    private void DrawTextPanel(Rect panelRect, string text, ref Vector2 scroll)
    {
        GUI.Box(panelRect, "Read");

        GUILayout.BeginArea(new Rect(panelRect.x + 16f, panelRect.y + 36f, panelRect.width - 32f, panelRect.height - 52f));
        scroll = GUILayout.BeginScrollView(scroll);
        GUILayout.Label(text, GetWrappedTextStyle(18));
        GUILayout.EndScrollView();
        GUILayout.EndArea();
    }

    private void ShowToast(string message, float seconds = 1.5f)
    {
        _toastMessage = message;
        _toastUntil = Time.unscaledTime + Mathf.Max(0.1f, seconds);
    }

    private void DrawToast()
    {
        if (string.IsNullOrEmpty(_toastMessage) || Time.unscaledTime > _toastUntil)
        {
            return;
        }

        Rect r = new Rect(24f, Screen.height - 70f, Screen.width - 48f, 40f);
        Color prev = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, 0.55f);
        GUI.DrawTexture(r, Texture2D.whiteTexture);
        GUI.color = Color.white;
        GUI.Label(new Rect(r.x + 12f, r.y + 10f, r.width - 24f, 24f), _toastMessage);
        GUI.color = prev;
    }
    private void DrawDimBackground(float alpha)
    {
        Color previousColor = GUI.color;
        GUI.color = new Color(0f, 0f, 0f, alpha);
        GUI.DrawTexture(new Rect(0f, 0f, Screen.width, Screen.height), Texture2D.whiteTexture);
        GUI.color = previousColor;
    }

    private GUIStyle GetWrappedTextStyle(int fontSize)
    {
        GUIStyle style = new GUIStyle(GUI.skin.label)
        {
            wordWrap = true,
            fontSize = fontSize,
            richText = true,
            alignment = TextAnchor.UpperLeft
        };
        style.padding = new RectOffset(6, 6, 6, 6);
        return style;
    }

    private Rect FitTextureRect(Texture2D texture, Rect bounds)
    {
        float aspect = texture.width / (float)texture.height;
        float drawWidth = bounds.width;
        float drawHeight = drawWidth / aspect;

        if (drawHeight > bounds.height)
        {
            drawHeight = bounds.height;
            drawWidth = drawHeight * aspect;
        }

        float x = bounds.x + (bounds.width - drawWidth) * 0.5f;
        float y = bounds.y + (bounds.height - drawHeight) * 0.5f;
        return new Rect(x, y, drawWidth, drawHeight);
    }
}






