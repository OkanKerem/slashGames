using System.Collections.Generic;
using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Level")]
    [SerializeField] private LevelDataSO currentLevelData;

    public LevelDataSO CurrentLevelData => currentLevelData;
    public List<LevelDataSO.OrderData> ActiveOrders => currentLevelData != null ? currentLevelData.orders : null;
    public bool IsGameEnded => isGameEnded;

    public event Action OnGameWin;
    public event Action OnGameFail;

    private bool isGameEnded;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void TriggerWin()
    {
        if (isGameEnded)
        {
            return;
        }

        isGameEnded = true;
        Debug.Log("<color=green>GAME WIN:</color> All orders completed.");
        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.PlayLevelFinishEffect();
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlayLevelFinishSound();
        }

        OnGameWin?.Invoke();
    }

    public void TriggerFail()
    {
        if (isGameEnded)
        {
            return;
        }

        isGameEnded = true;

        if (EffectManager.Instance != null)
        {
            EffectManager.Instance.PlayLevelFinishEffect();
        }

       

        OnGameFail?.Invoke();
    }
}
