using System.Collections.Generic;
using UnityEngine;

public class MinionHealthBarManager : MonoBehaviour
{
    [SerializeField] private MinionHealthBarPool minionHealthBarPool;
    private Dictionary<MinionEntity, MinionHealthBarView> activeMinionHealthBars = new();

    public void Initialize()
    {
        if (minionHealthBarPool == null)
        {
            DLog.Error("[MinionHealthBarManager] minionHealthBarPool이 할당되지 않음");
        }
    }

    public void OnMinionSpawned(MinionEntity minion)
    {
        if (minion == null)
            return;

        if (minionHealthBarPool == null)
        {
            DLog.Error("[MinionHealthBarManager] minionHealthBarPool이 null");
            return;
        }

        var healthBarView = minionHealthBarPool.Get(minion);
        if (healthBarView != null)
        {
            activeMinionHealthBars[minion] = healthBarView;
        }
    }

    public void OnMinionDespawned(MinionEntity minion)
    {
        if (minion == null)
            return;

        if (activeMinionHealthBars.TryGetValue(minion, out var healthBarView))
        {
            if (minionHealthBarPool != null)
            {
                minionHealthBarPool.Return(healthBarView);
            }
            activeMinionHealthBars.Remove(minion);
            DLog.Info($"[MinionHealthBarManager] 미니언 체력바 회수: {minion.name}");
        }
    }

    private void OnDestroy()
    {
        activeMinionHealthBars.Clear();
    }
}
