using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController Instance;

    [Header("Fly Images")]
    [SerializeField] private Image flyingOrderImage;
    [SerializeField] private Image flyingRackImage;

    [Header("Rack UI")]
    [SerializeField] private Image[] rackSlotImages;

    [Header("End Screens")]
    [SerializeField] private RectTransform winPanelRoot;
    [SerializeField] private RectTransform losePanelRoot;
    [SerializeField] private Button winRestartButton;
    [SerializeField] private Button loseRestartButton;

    [Header("End Screen Animation")]
    [SerializeField] private float endPanelOpenDelay = 0.4f;
    [SerializeField] private float panelScaleDuration = 0.35f;
    [SerializeField] private Ease panelScaleEase = Ease.OutBack;

    private Tween currentOrderFlyTween;
    private Tween currentRackFlyTween;
    private Tween winPanelTween;
    private Tween losePanelTween;
    private Coroutine endPanelRevealRoutine;

    private void Awake()
    {
        Instance = this;

        HideEndPanelImmediate(winPanelRoot, ref winPanelTween);
        HideEndPanelImmediate(losePanelRoot, ref losePanelTween);
    }

    private void OnEnable()
    {
        SubscribeToGameManager();
        SubscribeRestartButtons();
    }

    private void Start()
    {
        if (flyingOrderImage != null)
        {
            flyingOrderImage.gameObject.SetActive(false);
        }

        if (flyingRackImage != null)
        {
            flyingRackImage.gameObject.SetActive(false);
        }

        InitializeRackSlots();

        if (GameManager.Instance != null)
        {
            SubscribeToGameManager();
        }
        else
        {
            StartCoroutine(SubscribeWhenGameManagerReady());
        }
    }

    private void OnDisable()
    {
        StopEndPanelReveal();
        UnsubscribeFromGameManager();
        UnsubscribeRestartButtons();
    }

    private IEnumerator SubscribeWhenGameManagerReady()
    {
        while (GameManager.Instance == null)
        {
            yield return null;
        }

        SubscribeToGameManager();
    }

    private void SubscribeToGameManager()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnGameWin -= HandleGameWin;
        GameManager.Instance.OnGameFail -= HandleGameFail;
        GameManager.Instance.OnGameWin += HandleGameWin;
        GameManager.Instance.OnGameFail += HandleGameFail;
    }

    private void UnsubscribeFromGameManager()
    {
        if (GameManager.Instance == null) return;

        GameManager.Instance.OnGameWin -= HandleGameWin;
        GameManager.Instance.OnGameFail -= HandleGameFail;
    }

    private void SubscribeRestartButtons()
    {
        if (winRestartButton != null)
        {
            winRestartButton.onClick.AddListener(RestartLevel);
        }

        if (loseRestartButton != null)
        {
            loseRestartButton.onClick.AddListener(RestartLevel);
        }
    }

    private void UnsubscribeRestartButtons()
    {
        if (winRestartButton != null)
        {
            winRestartButton.onClick.RemoveListener(RestartLevel);
        }

        if (loseRestartButton != null)
        {
            loseRestartButton.onClick.RemoveListener(RestartLevel);
        }
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void HandleGameWin()
    {
        StopEndPanelReveal();
        HideEndPanelImmediate(losePanelRoot, ref losePanelTween);
        HideEndPanelImmediate(winPanelRoot, ref winPanelTween);
        endPanelRevealRoutine = StartCoroutine(ShowWinPanelAfterDelay());
    }

    private void HandleGameFail()
    {
        StopEndPanelReveal();
        HideEndPanelImmediate(winPanelRoot, ref winPanelTween);
        HideEndPanelImmediate(losePanelRoot, ref losePanelTween);
        endPanelRevealRoutine = StartCoroutine(ShowLosePanelAfterDelay());
    }

    private void StopEndPanelReveal()
    {
        if (endPanelRevealRoutine != null)
        {
            StopCoroutine(endPanelRevealRoutine);
            endPanelRevealRoutine = null;
        }
    }

    private IEnumerator ShowWinPanelAfterDelay()
    {
        if (endPanelOpenDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(endPanelOpenDelay);
        }

        ShowEndPanelAnimated(winPanelRoot, ref winPanelTween);
        endPanelRevealRoutine = null;
    }

    private IEnumerator ShowLosePanelAfterDelay()
    {
        if (endPanelOpenDelay > 0f)
        {
            yield return new WaitForSecondsRealtime(endPanelOpenDelay);
        }

        ShowEndPanelAnimated(losePanelRoot, ref losePanelTween);
        endPanelRevealRoutine = null;
    }

    private static void HideEndPanelImmediate(RectTransform panel, ref Tween activeTween)
    {
        if (panel == null) return;

        activeTween?.Kill();
        panel.localScale = Vector3.zero;
        panel.gameObject.SetActive(false);
    }

    private void ShowEndPanelAnimated(RectTransform panel, ref Tween activeTween)
    {
        if (panel == null) return;

        activeTween?.Kill();
        panel.gameObject.SetActive(true);
        panel.localScale = Vector3.zero;

        activeTween = panel
            .DOScale(Vector3.one, panelScaleDuration)
            .SetEase(panelScaleEase)
            .SetUpdate(true);
    }

    public void InitializeRackSlots()
    {
        if (rackSlotImages == null) return;

        for (int i = 0; i < rackSlotImages.Length; i++)
        {
            if (rackSlotImages[i] == null) continue;
            rackSlotImages[i].enabled = false;
            rackSlotImages[i].sprite = null;
        }
    }

    public void PlayOrderFly(Sprite iconSprite, Vector3 worldStartPosition, Image targetImage, float duration, Ease ease)
    {
        currentOrderFlyTween = UIFlyAnimationUtility.Play(
            flyingOrderImage,
            iconSprite,
            worldStartPosition,
            targetImage,
            duration,
            ease,
            currentOrderFlyTween);
    }

    public Vector3 GetRackSlotWorldPosition(int rackIndex)
    {
        if (rackSlotImages == null || rackIndex < 0 || rackIndex >= rackSlotImages.Length)
        {
            return Vector3.zero;
        }

        Image image = rackSlotImages[rackIndex];
        if (image == null)
        {
            return Vector3.zero;
        }

        return RectTransformToWorldPosition(image.rectTransform);
    }

    public void SetRackSlotIcon(int rackIndex, Sprite sprite, bool visible)
    {
        if (rackSlotImages == null || rackIndex < 0 || rackIndex >= rackSlotImages.Length)
        {
            return;
        }

        Image image = rackSlotImages[rackIndex];
        if (image == null)
        {
            return;
        }

        image.sprite = sprite;
        image.enabled = visible;
    }

    private static Vector3 RectTransformToWorldPosition(RectTransform rectTransform)
    {
        if (rectTransform == null)
        {
            return Vector3.zero;
        }

        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            return rectTransform.position;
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

    public void ShowRackIconAndPlayFly(TileTypeSO tileType, int rackIndex, Vector3 worldStartPosition, float duration, Ease ease)
    {
        if (tileType == null || rackSlotImages == null || rackIndex < 0 || rackIndex >= rackSlotImages.Length)
        {
            return;
        }

        Image targetImage = rackSlotImages[rackIndex];
        if (targetImage == null)
        {
            return;
        }

        targetImage.sprite = tileType.icon;
        targetImage.enabled = true;

        currentRackFlyTween = UIFlyAnimationUtility.Play(
            flyingRackImage,
            tileType.icon,
            worldStartPosition,
            targetImage,
            duration,
            ease,
            currentRackFlyTween);
    }
}
