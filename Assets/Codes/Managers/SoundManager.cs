using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;

    [Header("Output")]
    [SerializeField] private AudioSource audioSource;

    [Header("Clips")]
    [SerializeField] private AudioClip tileClickClip;
    [SerializeField] private AudioClip advanceOrderClip;
    [SerializeField] private AudioClip levelFinishClip;

    [Header("Volumes")]
    [Range(0f, 1f)]
    [SerializeField] private float tileClickVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float advanceOrderVolume = 1f;
    [Range(0f, 1f)]
    [SerializeField] private float levelFinishVolume = 1f;

    private void Awake()
    {
        Instance = this;

        if (audioSource == null)
        {
            audioSource = GetComponent<AudioSource>();
            if (audioSource == null)
            {
                audioSource = gameObject.AddComponent<AudioSource>();
            }
        }

        audioSource.playOnAwake = false;
    }

    public void PlayTileClickSound()
    {
        PlayOneShot(tileClickClip, tileClickVolume);
    }

    public void PlayAdvanceOrderSound()
    {
        PlayOneShot(advanceOrderClip, advanceOrderVolume);
    }

    public void PlayLevelFinishSound()
    {
        PlayOneShot(levelFinishClip, levelFinishVolume);
    }

    private void PlayOneShot(AudioClip clip, float volumeScale)
    {
        if (clip == null || audioSource == null)
        {
            return;
        }

        audioSource.PlayOneShot(clip, volumeScale);
    }
}
