using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class RackManager : MonoBehaviour
{
    public static RackManager Instance;

    [Header("Settings")]
    public int maxSlots = 6;

    [Header("Rack UI Animation")]
    [SerializeField] private float flyDuration = 0.35f;
    [SerializeField] private Ease flyEase = Ease.OutCubic;

    private List<TileController> tilesInRack = new List<TileController>();

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        if (UIController.Instance != null)
        {
            UIController.Instance.InitializeRackSlots();
        }
    }

    public bool AddToRack(TileController tile)
    {
        if (tilesInRack.Count >= maxSlots)
        {
            return false;
        }

        tilesInRack.Add(tile);

        int rackIndex = tilesInRack.Count - 1;

        tile.SetInRack(true);
        tile.gameObject.SetActive(false);

        ShowAndAnimateRackImage(tile, rackIndex);

        Debug.Log($"<color=orange>Rack:</color> Tile added. {tilesInRack.Count}/{maxSlots} slots used.");

        // Rack'e yeni bir şey gelince order'ları tekrar kontrol et
        if (OrderManager.Instance != null)
        {
            OrderManager.Instance.TryAutoFulfillFromRack();
        }

        if (tilesInRack.Count >= maxSlots)
        {
            TriggerFailState();
        }

        return true;
    }

    private void ShowAndAnimateRackImage(TileController tile, int rackIndex)
    {
        if (tile == null || tile.TileType == null || UIController.Instance == null) return;

        UIController.Instance.ShowRackIconAndPlayFly(
            tile.TileType,
            rackIndex,
            tile.transform.position,
            flyDuration,
            flyEase
        );
    }

    private void TriggerFailState()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.TriggerFail();
        }
    }

    public bool TryGetFlyStartWorldForFirstTileOfType(TileTypeSO type, out Vector3 worldPosition)
    {
        worldPosition = default;

        if (type == null || UIController.Instance == null)
        {
            return false;
        }

        for (int i = 0; i < tilesInRack.Count; i++)
        {
            TileController tile = tilesInRack[i];
            if (tile == null || tile.TileType != type)
            {
                continue;
            }

            worldPosition = UIController.Instance.GetRackSlotWorldPosition(i);
            return true;
        }

        return false;
    }

    public bool RemoveFirstTileOfType(TileTypeSO type)
    {
        if (type == null)
        {
            return false;
        }

        for (int i = 0; i < tilesInRack.Count; i++)
        {
            TileController tile = tilesInRack[i];
            if (tile == null || tile.TileType != type)
            {
                continue;
            }

            tilesInRack.RemoveAt(i);
            Destroy(tile.gameObject);
            RebuildRackSlotVisuals();
            return true;
        }

        return false;
    }

    private void RebuildRackSlotVisuals()
    {
        if (UIController.Instance == null)
        {
            return;
        }

        for (int i = 0; i < maxSlots; i++)
        {
            if (i < tilesInRack.Count && tilesInRack[i] != null && tilesInRack[i].TileType != null)
            {
                TileTypeSO t = tilesInRack[i].TileType;
                UIController.Instance.SetRackSlotIcon(i, t.icon, true);
            }
            else
            {
                UIController.Instance.SetRackSlotIcon(i, null, false);
            }
        }
    }
}