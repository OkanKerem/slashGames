using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class OrderView : MonoBehaviour
{
    [Serializable]
    private class OrderUISlot
    {
        public GameObject rootObject;
        public Image[] orderIcons = new Image[3];
        public GameObject[] orderMasks = new GameObject[3];
        public GameObject finishedIcon;
    }

    [Header("Slots")]
    [SerializeField] private OrderUISlot[] orderUISlots = new OrderUISlot[3];

    [Header("Collect Fly")]
    [SerializeField] private float flyDuration = 0.35f;
    [SerializeField] private Ease flyEase = Ease.OutCubic;

    [Header("Replace Animation")]
    [SerializeField] private float beforeScaleDownDelay = 0.08f;
    [SerializeField] private float scaleDownDuration = 0.12f;
    [SerializeField] private float scaleUpDuration = 0.16f;
    [SerializeField] private float scaleDownValue = 0.82f;
    [SerializeField] private Ease scaleDownEase = Ease.InBack;
    [SerializeField] private Ease scaleUpEase = Ease.OutBack;

    public int MaxVisibleOrders => orderUISlots != null ? orderUISlots.Length : 0;

    public float CollectFlyDuration => flyDuration;

    public void Refresh(List<LevelDataSO.OrderData> allOrders, int[] visibleOrderIndices, int[] orderProgress, bool[] completedOrders)
    {
        for (int slotIndex = 0; slotIndex < MaxVisibleOrders; slotIndex++)
        {
            int orderIndex = visibleOrderIndices != null && slotIndex < visibleOrderIndices.Length
                ? visibleOrderIndices[slotIndex]
                : -1;

            bool hasOrder = IsValidOrder(orderIndex, allOrders) && !completedOrders[orderIndex];

            if (hasOrder)
            {
                ShowOrder(slotIndex, allOrders[orderIndex], orderProgress[orderIndex]);
            }
            else
            {
                ShowFinishedState(slotIndex);
            }
        }
    }

    public void PlayOrderCollectFly(Sprite iconSprite, Vector3 worldStartPosition, int slotIndex, int iconIndex)
    {
        if (UIController.Instance == null) return;

        Image targetImage = GetTargetIcon(slotIndex, iconIndex);
        UIController.Instance.PlayOrderFly(iconSprite, worldStartPosition, targetImage, flyDuration, flyEase);
    }

    public void PlaySlotReplaceAnimation(int slotIndex, Action onMiddleSwap, Action onFinished)
    {
        Transform slotTransform = GetSlotTransform(slotIndex);
        if (slotTransform == null)
        {
            onMiddleSwap?.Invoke();
            onFinished?.Invoke();
            return;
        }

        slotTransform.DOKill();

        Sequence seq = DOTween.Sequence();
        seq.AppendInterval(beforeScaleDownDelay);
        seq.Append(slotTransform.DOScale(scaleDownValue, scaleDownDuration).SetEase(scaleDownEase));
        seq.AppendCallback(() =>
        {
            onMiddleSwap?.Invoke();
        });
        seq.Append(slotTransform.DOScale(Vector3.one, scaleUpDuration).SetEase(scaleUpEase));
        seq.OnComplete(() =>
        {
            onFinished?.Invoke();
        });
    }

    public Vector3 GetSlotWorldPosition(int slotIndex)
    {
        Transform slotTransform = GetSlotTransform(slotIndex);
        return ConvertUIToWorldPosition(slotTransform);
    }

    private void ShowOrder(int slotIndex, LevelDataSO.OrderData orderData, int progress)
    {
        if (!IsValidSlotIndex(slotIndex)) return;

        OrderUISlot slot = orderUISlots[slotIndex];
        if (slot == null) return;

        SetRootVisible(slot, true);
        SetFinishedIconVisible(slot, false);

        TileTypeSO tileType = orderData != null ? orderData.tileType : null;
        int requiredAmount = orderData != null ? Mathf.Max(1, orderData.amount) : 1;

        int iconCount = slot.orderIcons != null ? slot.orderIcons.Length : 0;
        for (int iconIndex = 0; iconIndex < iconCount; iconIndex++)
        {
            bool shouldShowIcon = iconIndex < requiredAmount;
            bool collected = iconIndex < progress;

            SetIcon(slot, iconIndex, shouldShowIcon, tileType);
            SetMask(slot, iconIndex, shouldShowIcon && !collected);
        }
    }

    private void ShowFinishedState(int slotIndex)
    {
        if (!IsValidSlotIndex(slotIndex)) return;

        OrderUISlot slot = orderUISlots[slotIndex];
        if (slot == null) return;

        SetRootVisible(slot, true);
        SetFinishedIconVisible(slot, true);
        HideOrderContent(slot);
    }

    private void HideOrderContent(OrderUISlot slot)
    {
        if (slot == null) return;

        if (slot.orderIcons != null)
        {
            for (int i = 0; i < slot.orderIcons.Length; i++)
            {
                if (slot.orderIcons[i] != null)
                {
                    slot.orderIcons[i].gameObject.SetActive(false);
                }
            }
        }

        if (slot.orderMasks != null)
        {
            for (int i = 0; i < slot.orderMasks.Length; i++)
            {
                if (slot.orderMasks[i] != null)
                {
                    slot.orderMasks[i].SetActive(false);
                }
            }
        }
    }

    private void SetRootVisible(OrderUISlot slot, bool visible)
    {
        if (slot != null && slot.rootObject != null)
        {
            slot.rootObject.SetActive(visible);
        }
    }

    private void SetFinishedIconVisible(OrderUISlot slot, bool visible)
    {
        if (slot != null && slot.finishedIcon != null)
        {
            slot.finishedIcon.SetActive(visible);
        }
    }

    private Image GetTargetIcon(int slotIndex, int iconIndex)
    {
        if (!IsValidSlotIndex(slotIndex)) return null;

        OrderUISlot slot = orderUISlots[slotIndex];
        if (slot == null || slot.orderIcons == null) return null;
        if (iconIndex < 0 || iconIndex >= slot.orderIcons.Length) return null;

        return slot.orderIcons[iconIndex];
    }

    private Transform GetSlotTransform(int slotIndex)
    {
        if (!IsValidSlotIndex(slotIndex)) return null;

        GameObject root = orderUISlots[slotIndex].rootObject;
        return root != null ? root.transform : null;
    }

    private bool IsValidSlotIndex(int slotIndex)
    {
        return orderUISlots != null && slotIndex >= 0 && slotIndex < orderUISlots.Length;
    }

    private static bool IsValidOrder(int orderIndex, List<LevelDataSO.OrderData> allOrders)
    {
        return allOrders != null && orderIndex >= 0 && orderIndex < allOrders.Count;
    }

    private void SetIcon(OrderUISlot slot, int iconIndex, bool visible, TileTypeSO tileType)
    {
        if (slot == null || slot.orderIcons == null) return;
        if (iconIndex < 0 || iconIndex >= slot.orderIcons.Length) return;

        Image image = slot.orderIcons[iconIndex];
        if (image == null) return;

        image.gameObject.SetActive(visible);
        if (visible)
        {
            image.sprite = tileType != null ? tileType.icon : null;
        }
    }

    private void SetMask(OrderUISlot slot, int iconIndex, bool visible)
    {
        if (slot == null || slot.orderMasks == null) return;
        if (iconIndex < 0 || iconIndex >= slot.orderMasks.Length) return;

        GameObject mask = slot.orderMasks[iconIndex];
        if (mask != null)
        {
            mask.SetActive(visible);
        }
    }

    private static Vector3 ConvertUIToWorldPosition(Transform uiTransform)
    {
        if (uiTransform == null)
        {
            return Vector3.zero;
        }

        RectTransform rectTransform = uiTransform as RectTransform;
        Camera mainCamera = Camera.main;

        if (rectTransform == null || mainCamera == null)
        {
            return uiTransform.position;
        }

        Canvas canvas = rectTransform.GetComponentInParent<Canvas>();
        Camera uiCamera = null;

        if (canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay)
        {
            uiCamera = canvas.worldCamera;
        }

        Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(uiCamera, rectTransform.position);

        float distance = Mathf.Abs(mainCamera.transform.position.z);
        if (distance < 0.01f)
        {
            distance = 10f;
        }

        Vector3 worldPoint = mainCamera.ScreenToWorldPoint(new Vector3(screenPoint.x, screenPoint.y, distance));
        worldPoint.z = 0f;
        return worldPoint;
    }
}