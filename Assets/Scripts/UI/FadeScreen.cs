using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class FadeScreen : MonoBehaviour
{
    public static FadeScreen Instance { get; private set; }

    Image _darkenScreen;

    readonly float _darkenDuration = 0.8f;

     void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    void Start()
    {
        _darkenScreen = GetComponent<Image>();
    }

    /// <summary>
    /// Darkens the screen 
    /// </summary>
    /// <returns></returns>
    public async UniTask DarkenScreen(float endAlpha)
    {
        if (endAlpha > 0)
        {
            _darkenScreen.enabled = true;
        }
        await _darkenScreen.DOFade(endAlpha, _darkenDuration);
        if (endAlpha <= 0)
        {
            _darkenScreen.enabled = false;
        }
    }
}
