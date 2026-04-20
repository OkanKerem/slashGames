using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class TileController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private SpriteRenderer backgroundRenderer;

    [Header("State")]
    private TileTypeSO tileType;
    private int layer;
    private int blockingCount;
    private List<TileController> tilesUnderMe = new List<TileController>();
    private bool isInRack = false;
    private bool hasVisualStateInitialized;
    private bool wasInteractable;
    private Tween backgroundColorTween;
    private Tween iconColorTween;
    [SerializeField] private float unlockColorTweenDuration = 0.18f;
    [SerializeField] private Ease unlockColorTweenEase = Ease.OutQuad;
    public TileTypeSO TileType => tileType;
    public int Layer => layer;
    public bool IsInteractable => blockingCount <= 0;

    // This method sets tile visuals and logic layer data.
    public void Initialize(TileTypeSO type, int layerLevel)
    {
        tileType = type;
        layer = layerLevel;

        if (iconRenderer != null && tileType != null)
        {
            iconRenderer.sprite = tileType.icon;
        }

        ApplySortingBase(layer * 10);
    }

    public void ApplySortingBase(int sortingBase)
    {
        if (backgroundRenderer != null)
        {
            backgroundRenderer.sortingOrder = sortingBase;
        }

        if (iconRenderer != null)
        {
            // Icon is always one level above its own background.
            iconRenderer.sortingOrder = sortingBase + 1;
        }
    }

    public void SetInitialBlockState(int count)
    {
        blockingCount = count;
        UpdateVisuals();
    }

    public void AddTileToDependencyList(TileController underTile)
    {
        if (!tilesUnderMe.Contains(underTile))
        {
            tilesUnderMe.Add(underTile);
        }
    }
 

    

    public void SetInRack(bool state)
    {
        isInRack = state;
    }

    private void OnMouseDown()
    {
        // Cannot click blocked tiles or tiles already in the rack
        if (!IsInteractable || isInRack) return;

        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.PlayTileClickEffect(transform.position);
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayTileClickSound();
        }

      
        bool isMatch = OrderManager.Instance.TryMatchOrder(this.tileType, transform.position);

        if (isMatch)
        {
            
            OnTileCollected();

            // For now, destroy. Later: Animate to Order Tray.
            Destroy(gameObject);
        }
        else
        {
         
            bool addedToRack = RackManager.Instance.AddToRack(this);

            if (addedToRack)
            {
                // Even if it goes to the rack, it's removed from the board,
                // so we must unlock the tiles underneath.
                OnTileCollected();
            }
        }
    }
    private void UpdateVisuals()
    {
        bool isInteractableNow = IsInteractable;
        Color visualColor = isInteractableNow ? Color.white : new Color(0.5f, 0.5f, 0.5f, 1f);
        bool shouldAnimateUnlock = hasVisualStateInitialized && !wasInteractable && isInteractableNow;

        if (backgroundRenderer != null)
        {
            backgroundColorTween?.Kill();
            if (shouldAnimateUnlock)
            {
                backgroundColorTween = backgroundRenderer.DOColor(visualColor, unlockColorTweenDuration).SetEase(unlockColorTweenEase);
            }
            else
            {
                backgroundRenderer.color = visualColor;
            }
        }

        if (iconRenderer != null)
        {
            iconColorTween?.Kill();
            if (shouldAnimateUnlock)
            {
                iconColorTween = iconRenderer.DOColor(visualColor, unlockColorTweenDuration).SetEase(unlockColorTweenEase);
            }
            else
            {
                iconRenderer.color = visualColor;
            }
        }

        wasInteractable = isInteractableNow;
        hasVisualStateInitialized = true;
    }

    public void OnTileCollected()
    {
        foreach (var tile in tilesUnderMe)
        {
            tile.RemoveBlocker();
        }
    }

   private void RemoveBlocker()
{
    blockingCount = Mathf.Max(0, blockingCount - 1);
    UpdateVisuals();
}
}