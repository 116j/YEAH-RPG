using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;

public class BackgroundMusicManager : MonoBehaviour
{
    [SerializeField]
    AudioClip _battleMusic;
    [SerializeField]
    AudioClip _explorationMusic;

    public static BackgroundMusicManager Instance { get; set; }

    readonly float _fadeDuration = 1f;
    AudioSource _audioSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        _audioSource = GetComponent<AudioSource>();
    }

    public async void StartBattleMusic()
    {
        await _audioSource.DOFade(0, _fadeDuration);
        _audioSource.Stop();
        _audioSource.volume = 0.3f;
        _audioSource.clip = _battleMusic;
        _audioSource.Play();
    }

    public async void EndBattleMusic()
    {
        await _audioSource.DOFade(0, _fadeDuration);
        _audioSource.Stop();
        _audioSource.volume = 0.3f;
        _audioSource.clip = _explorationMusic;
        _audioSource.Play();
    }

}
