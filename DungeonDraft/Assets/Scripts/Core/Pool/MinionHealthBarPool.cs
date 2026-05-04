using System.Collections.Generic;
using UnityEngine;

public class MinionHealthBarPool : MonoBehaviour
{
    [SerializeField] private GameObject minionHealthBarPrefab;
    [SerializeField] private int initialSize = 10;
    [SerializeField] private Transform poolParent;

    private Queue<MinionHealthBarView> availablePool = new();
    private List<MinionHealthBarView> activePool = new();

    private void Awake()
    {
        if (poolParent == null)
            poolParent = transform;

        PreWarmPool();
    }

    private void PreWarmPool()
    {
        if (minionHealthBarPrefab == null)
        {
            DLog.Warning("[MinionHealthBarPool] minionHealthBarPrefab이 설정되지 않음");
            return;
        }

        for (int i = 0; i < initialSize; i++)
        {
            var instance = Instantiate(minionHealthBarPrefab, poolParent);
            var view = instance.GetComponent<MinionHealthBarView>();
            if (view != null)
            {
                view.gameObject.SetActive(false);
                availablePool.Enqueue(view);
            }
        }

        DLog.Info($"[MinionHealthBarPool] 풀 예열 완료: {initialSize}개");
    }

    public MinionHealthBarView Get(MinionEntity minion)
    {
        if (minion == null)
        {
            DLog.Warning("[MinionHealthBarPool] minion이 null");
            return null;
        }

        MinionHealthBarView view;

        if (availablePool.Count > 0)
        {
            view = availablePool.Dequeue();
        }
        else
        {
            if (minionHealthBarPrefab == null)
            {
                DLog.Error("[MinionHealthBarPool] 동적 생성 실패: prefab이 null");
                return null;
            }

            var instance = Instantiate(minionHealthBarPrefab, poolParent);
            view = instance.GetComponent<MinionHealthBarView>();
        }

        if (view != null)
        {
            view.gameObject.SetActive(true);
            activePool.Add(view);
            view.Initialize(minion, Camera.main);
        }

        return view;
    }

    public void Return(MinionHealthBarView view)
    {
        if (view == null)
        {
            DLog.Warning("[MinionHealthBarPool] view가 null");
            return;
        }

        if (!activePool.Remove(view))
        {
            DLog.Warning("[MinionHealthBarPool] activePool에 없는 view");
            return;
        }

        view.gameObject.SetActive(false);
        availablePool.Enqueue(view);
    }

    public int AvailableCount => availablePool.Count;
    public int ActiveCount => activePool.Count;
}
