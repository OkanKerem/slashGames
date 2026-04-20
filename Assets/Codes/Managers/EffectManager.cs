using UnityEngine;

public class EffectManager : MonoBehaviour
{
    public static EffectManager Instance;

    [Header("Preloaded Effects (No Instantiate)")]
    [SerializeField] private ParticleSystem[] onTileClickEffects;
    [SerializeField] private ParticleSystem[] onAdvanceOrderEffects;
    [SerializeField] private ParticleSystem[] onLevelFinishEffects;

    private int nextTileClickEffectIndex;
    private int nextAdvanceOrderEffectIndex;
    private int nextLevelFinishEffectIndex;

    private void Awake()
    {
        Instance = this;
    }

    public void PlayTileClickEffect(Vector3 worldPosition)
    {
        PlayFromPool(onTileClickEffects, ref nextTileClickEffectIndex, worldPosition);
    }

    public void PlayAdvanceOrderEffect(Vector3 worldPosition)
    {
        PlayFromPool(onAdvanceOrderEffects, ref nextAdvanceOrderEffectIndex, worldPosition);
    }

    public void PlayLevelFinishEffect(Vector3 worldPosition)
    {
        PlayFromPool(onLevelFinishEffects, ref nextLevelFinishEffectIndex, worldPosition);
    }

    public void PlayLevelFinishEffect()
    {
        Vector3 position = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        PlayLevelFinishEffect(position);
    }

    private void PlayFromPool(ParticleSystem[] pool, ref int nextIndex, Vector3 worldPosition)
    {
        if (pool == null || pool.Length == 0)
        {
            return;
        }

        for (int tries = 0; tries < pool.Length; tries++)
        {
            int index = (nextIndex + tries) % pool.Length;
            ParticleSystem effect = pool[index];
            if (effect == null) continue;

            effect.transform.position = worldPosition;
            effect.gameObject.SetActive(true);
            effect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            effect.Play(true);

            nextIndex = (index + 1) % pool.Length;
            return;
        }
    }
}
