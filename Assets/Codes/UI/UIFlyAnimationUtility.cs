using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public static class UIFlyAnimationUtility
{
    public static Tween Play(
        Image flyingImage,
        Sprite iconSprite,
        Vector3 worldStartPosition,
        Image targetImage,
        float duration,
        Ease ease,
        Tween activeTween)
    {
        if (flyingImage == null || targetImage == null)
        {
            return activeTween;
        }

        activeTween?.Kill();

        flyingImage.sprite = iconSprite;
        flyingImage.rectTransform.position = WorldToScreenPosition(worldStartPosition);
        flyingImage.gameObject.SetActive(true);

        RectTransform parentRect = targetImage.rectTransform.parent as RectTransform;
        if (parentRect != null)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(parentRect);
        }
        Canvas.ForceUpdateCanvases();

        return flyingImage.rectTransform
            .DOMove(targetImage.rectTransform.position, duration)
            .SetEase(ease)
            .OnComplete(() =>
            {
                if (flyingImage != null)
                {
                    flyingImage.gameObject.SetActive(false);
                }
            });
    }

    private static Vector3 WorldToScreenPosition(Vector3 worldPosition)
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return worldPosition;
        }

        Vector3 screenPoint = mainCamera.WorldToScreenPoint(worldPosition);
        screenPoint.z = 0f;
        return screenPoint;
    }
}
