using UnityEngine;

public class UIHUD : UIBase
{
    public class Data : IUIData
    {
        public PlayerEntity player;
    }

    [SerializeField] private UIElement_playerHealthBar playerHealthBar;
    [SerializeField] private MinionHealthBarManager minionHealthBarManager;

    private PlayerEntity player;
    private RoomManager roomManager;

    public override void Init(IUIData data = null)
    {
        base.Init(data);

        if (data is Data hudData)
        {
            player = hudData.player;
        }

        if (player == null)
        {
            DLog.Error("[UIHUD] PlayerEntity가 null");
            return;
        }

        InitializePlayerHealthBar();
        InitializeMinionHealthBarManager();
        SubscribeToRoomEvents();
    }

    private void InitializePlayerHealthBar()
    {
        if (playerHealthBar == null)
        {
            DLog.Error("[UIHUD] playerHealthBar가 할당되지 않음");
            return;
        }

        playerHealthBar.Initialize(new UIElement_playerHealthBar.Data { player = player });
    }

    private void InitializeMinionHealthBarManager()
    {
        if (minionHealthBarManager == null)
        {
            DLog.Error("[UIHUD] minionHealthBarManager가 할당되지 않음");
            return;
        }

        minionHealthBarManager.Initialize();
    }

    private void SubscribeToRoomEvents()
    {
        roomManager = FindFirstObjectByType<RoomManager>();
        if (roomManager == null)
        {
            DLog.Warning("[UIHUD] RoomManager를 찾을 수 없음");
            return;
        }

        if (minionHealthBarManager == null)
        {
            DLog.Error("[UIHUD] minionHealthBarManager가 할당되지 않음");
            return;
        }

        roomManager.onMinionSpawned += minionHealthBarManager.OnMinionSpawned;
        roomManager.onMinionDespawned += minionHealthBarManager.OnMinionDespawned;
    }

    private void UnsubscribeFromRoomEvents()
    {
        if (roomManager == null)
            return;

        roomManager.onMinionSpawned -= minionHealthBarManager.OnMinionSpawned;
        roomManager.onMinionDespawned -= minionHealthBarManager.OnMinionDespawned;
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        if (playerHealthBar == null)
            playerHealthBar = GetComponentInChildren<UIElement_playerHealthBar>();
        if (minionHealthBarManager == null)
            minionHealthBarManager = GetComponentInChildren<MinionHealthBarManager>();
    }

    public override void OnHide()
    {
        UnsubscribeFromRoomEvents();
        base.OnHide();
    }

    public override void OnDestroy()
    {
        UnsubscribeFromRoomEvents();
        base.OnDestroy();
    }
}
