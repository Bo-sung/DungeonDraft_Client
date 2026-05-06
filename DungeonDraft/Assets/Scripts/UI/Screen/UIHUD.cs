using UnityEngine;

public class UIHUD : UIBase
{
    public class Data : IUIData
    {
        public PlayerEntity player;
    }

    [SerializeField] private UIElement_playerHealthBar playerHealthBar;
    [SerializeField] private MinionHealthBarManager minionHealthBarManager;
    [SerializeField] private UIElement_skillHotbar skillHotbar;
    [SerializeField] private UIElement_passiveSkillList passiveSkillList;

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
        InitializeSkillHotbar();
        InitializePassiveSkillList();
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

    private void InitializeSkillHotbar()
    {
        if (skillHotbar == null)
        {
            DLog.Warning("[UIHUD] skillHotbar가 할당되지 않음");
            return;
        }

        var skillComponent = player.GetComponent<SkillComponent>();
        if (skillComponent == null)
        {
            DLog.Warning("[UIHUD] SkillComponent를 찾을 수 없음");
            return;
        }

        skillHotbar.Initialize(new UIElement_skillHotbar.Data { skillComponent = skillComponent });
    }

    private void InitializePassiveSkillList()
    {
        if (passiveSkillList == null)
        {
            DLog.Warning("[UIHUD] passiveSkillList가 할당되지 않음");
            return;
        }

        var skillComponent = player.GetComponent<SkillComponent>();
        if (skillComponent == null)
        {
            DLog.Warning("[UIHUD] SkillComponent를 찾을 수 없음");
            return;
        }

        passiveSkillList.Initialize(new UIElement_passiveSkillList.Data { skillComponent = skillComponent });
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
        if (skillHotbar == null)
            skillHotbar = GetComponentInChildren<UIElement_skillHotbar>();
        if (passiveSkillList == null)
            passiveSkillList = GetComponentInChildren<UIElement_passiveSkillList>();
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
