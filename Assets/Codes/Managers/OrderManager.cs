using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class OrderManager : MonoBehaviour
{
    public static OrderManager Instance;

    [Header("Current Level Data")]
    private List<LevelDataSO.OrderData> allOrders = new List<LevelDataSO.OrderData>();
    private int[] orderProgress = new int[0];
    private bool[] completedOrders = new bool[0];

    [Header("Visible Slot State")]
    // Her slot şu anda hangi gerçek order index'ini gösteriyor?
    private int[] visibleOrderIndices = new int[0];

    // Görünür slotlara henüz verilmemiş sıradaki gerçek order index
    private int nextOrderDataIndex;

    [Header("View")]
    [SerializeField] private OrderView orderView;

    private bool isAnimating;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        List<LevelDataSO.OrderData> levelOrders = GameManager.Instance != null
            ? GameManager.Instance.ActiveOrders
            : null;

        InitializeOrders(levelOrders);
    }

    public void InitializeOrders(List<LevelDataSO.OrderData> levelOrders)
    {
        allOrders = levelOrders != null
            ? new List<LevelDataSO.OrderData>(levelOrders)
            : new List<LevelDataSO.OrderData>();

        int totalCount = allOrders.Count;
        orderProgress = new int[totalCount];
        completedOrders = new bool[totalCount];

        int maxVisible = orderView != null ? orderView.MaxVisibleOrders : 3;
        visibleOrderIndices = new int[maxVisible];

        for (int i = 0; i < visibleOrderIndices.Length; i++)
        {
            if (i < totalCount)
            {
                visibleOrderIndices[i] = i;
            }
            else
            {
                visibleOrderIndices[i] = -1;
            }
        }

        nextOrderDataIndex = Mathf.Min(maxVisible, totalCount);
        isAnimating = false;

        if (orderView != null)
        {
            orderView.gameObject.SetActive(totalCount > 0);
        }

        RefreshOrderView();

        // Level başında rack'te bir şey varsa onları da dene
        TryAutoFulfillFromRack();
    }

    public bool TryMatchOrder(TileTypeSO tappedTileType, Vector3 tileWorldPosition)
    {
        if (tappedTileType == null || isAnimating)
        {
            return false;
        }

        for (int slotIndex = 0; slotIndex < visibleOrderIndices.Length; slotIndex++)
        {
            int orderIndex = visibleOrderIndices[slotIndex];
            if (!IsValidOrderIndex(orderIndex)) continue;
            if (completedOrders[orderIndex]) continue;

            LevelDataSO.OrderData orderData = allOrders[orderIndex];
            if (orderData == null || orderData.tileType != tappedTileType) continue;

            int progressBeforeCollect = orderProgress[orderIndex];

            if (orderView != null && orderData.tileType != null)
            {
                orderView.PlayOrderCollectFly(
                    orderData.tileType.icon,
                    tileWorldPosition,
                    slotIndex,
                    progressBeforeCollect
                );
            }

            int requiredAmount = GetRequiredAmount(orderIndex);
            orderProgress[orderIndex] = Mathf.Min(orderProgress[orderIndex] + 1, requiredAmount);

            RefreshOrderView();

            if (orderProgress[orderIndex] >= requiredAmount)
            {
                CompleteOrder(slotIndex, orderIndex);
            }

            return true;
        }

        return false;
    }

    public void TryAutoFulfillFromRack()
    {
        if (!isActiveAndEnabled || isAnimating)
        {
            return;
        }

        StartCoroutine(AutoFulfillAllVisibleOrdersThenFinish());
    }

    private void CompleteOrder(int slotIndex, int completedOrderIndex)
    {
        isAnimating = true;
        completedOrders[completedOrderIndex] = true;

        PlayOrderCompleteEffect(slotIndex);

        if (orderView == null)
        {
            ReplaceCompletedSlot(slotIndex);
            RefreshOrderView();
            StartCoroutine(AutoFulfillAllVisibleOrdersThenFinish());
            return;
        }

        orderView.PlaySlotReplaceAnimation(
            slotIndex,
            () =>
            {
                ReplaceCompletedSlot(slotIndex);
                RefreshOrderView();
            },
            () =>
            {
                StartCoroutine(AutoFulfillAllVisibleOrdersThenFinish());
            });
    }

    private IEnumerator AutoFulfillAllVisibleOrdersThenFinish()
    {
        float flyWait = orderView != null ? orderView.CollectFlyDuration : 0.35f;
        yield return null;

        bool madeProgress;

        do
        {
            madeProgress = false;

            if (RackManager.Instance == null)
            {
                break;
            }

            for (int slotIndex = 0; slotIndex < visibleOrderIndices.Length; slotIndex++)
            {
                int orderIndex = visibleOrderIndices[slotIndex];

                if (!IsValidOrderIndex(orderIndex) || completedOrders[orderIndex])
                    continue;

                LevelDataSO.OrderData orderData = allOrders[orderIndex];
                if (orderData == null || orderData.tileType == null)
                    continue;

                int requiredAmount = GetRequiredAmount(orderIndex);
                int progress = orderProgress[orderIndex];

                if (progress >= requiredAmount)
                    continue;

                if (!RackManager.Instance.TryGetFlyStartWorldForFirstTileOfType(orderData.tileType, out Vector3 startWorld))
                    continue;

                if (!RackManager.Instance.RemoveFirstTileOfType(orderData.tileType))
                    continue;

                if (orderView != null)
                {
                    orderView.PlayOrderCollectFly(
                        orderData.tileType.icon,
                        startWorld,
                        slotIndex,
                        progress
                    );
                }

                orderProgress[orderIndex]++;
                RefreshOrderView();
                madeProgress = true;

                yield return new WaitForSeconds(flyWait);

                if (orderProgress[orderIndex] >= requiredAmount)
                {
                    CompleteOrder(slotIndex, orderIndex);
                    yield break;
                }
            }

        } while (madeProgress);

        FinishAnimationFlow();
    }

    private void ReplaceCompletedSlot(int slotIndex)
    {
        if (nextOrderDataIndex < allOrders.Count)
        {
            visibleOrderIndices[slotIndex] = nextOrderDataIndex;
            nextOrderDataIndex++;
        }
        else
        {
            visibleOrderIndices[slotIndex] = -1;
        }
    }

    private void FinishAnimationFlow()
    {
        isAnimating = false;

        if (AreAllOrdersCompleted())
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.TriggerWin();
            }

            if (orderView != null)
            {
                orderView.gameObject.SetActive(false);
            }
        }
    }

    private bool AreAllOrdersCompleted()
    {
        for (int i = 0; i < completedOrders.Length; i++)
        {
            if (!completedOrders[i])
            {
                return false;
            }
        }

        return true;
    }

    private void RefreshOrderView()
    {
        if (orderView == null) return;
        orderView.Refresh(allOrders, visibleOrderIndices, orderProgress, completedOrders);
    }

    private int GetRequiredAmount(int orderIndex)
    {
        if (!IsValidOrderIndex(orderIndex) || allOrders[orderIndex] == null)
        {
            return 1;
        }

        return Mathf.Max(1, allOrders[orderIndex].amount);
    }

    private bool IsValidOrderIndex(int orderIndex)
    {
        return orderIndex >= 0 && orderIndex < allOrders.Count;
    }

    private void PlayOrderCompleteEffect(int slotIndex)
    {
        /*
        if (EffectManager.Instance == null || orderView == null)
        {
            return;
        }

        Vector3 worldPosition = orderView.GetSlotWorldPosition(slotIndex);
        EffectManager.Instance.PlayAdvanceOrderEffect(worldPosition);
        */

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayAdvanceOrderSound();
        }
    }
}