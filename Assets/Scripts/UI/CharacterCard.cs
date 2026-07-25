using Cysharp.Threading.Tasks;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CharacterCard : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField]
    AudioClip _confirmSound;
    [SerializeField]
    Color _selectCardColor;
    [SerializeField]
    GameObject _playerPrefab;

    RectTransform _cardRect;
    Image _cardImage;
    Vector3 _originalScale;

    Tween _scaleTween;

    private void Start()
    {
        _cardRect = GetComponent<RectTransform>();
        _cardImage = GetComponent<Image>();
        _originalScale = _cardRect.localScale;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        _scaleTween?.Kill();
        _scaleTween = _cardRect.DOScale(_originalScale * 1.2f, 0.5f).SetEase(Ease.InQuad);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        _scaleTween?.Kill();
        _scaleTween = _cardRect.DOScale(_originalScale, 0.5f).SetEase(Ease.OutQuad);
    }

    public void SelectPlayer()
    {
        _cardImage.color = _selectCardColor;
        Instantiate(_playerPrefab);
        UIManager.Instance.StartGame();
        BackgroundMusicManager.Instance.EndBattleMusic();
    }
}
