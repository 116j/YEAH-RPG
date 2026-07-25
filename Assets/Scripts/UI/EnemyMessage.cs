using Cysharp.Threading.Tasks;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EnemyMessage : MonoBehaviour
{
    public static EnemyMessage Instance { get; set; }

    CancellationTokenSource _cancelClose = new CancellationTokenSource();

    TextMeshProUGUI _messageText;
    Image _messageWindow;
    bool _active;

    private void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        _messageText = transform.GetChild(0).GetComponent<TextMeshProUGUI>();
        _messageWindow = GetComponent<Image>();
    }

    public async UniTask ShowMessageAsync(string message, Vector3 enemyPos, Vector3 offset)
    {
        if (!_active)
        {
            transform.position = Camera.main.WorldToScreenPoint(enemyPos) + offset;
            _messageText.text = message;
            _messageText.gameObject.SetActive(true);
            _messageWindow.enabled = true;
            _active = true;

            await UniTask.Delay(3000);
            if (_cancelClose.Token.IsCancellationRequested)
            {
                return;
            }
            Close();
        }
    }

    public void Close()
    {
        _cancelClose?.Cancel();
        _cancelClose?.Dispose();
        _cancelClose = new CancellationTokenSource();
        _messageText.gameObject.SetActive(false);
        _messageWindow.enabled = false;
        _active = false;
    }

    public async UniTaskVoid ShowMessage(string message, Vector3 enemyPos, Vector3 offset)
    {
        if (!_active)
        {
            transform.position = Camera.main.WorldToScreenPoint(enemyPos) + offset;
            _messageText.text = message;
            _messageText.gameObject.SetActive(true);
            _messageWindow.enabled = true;
            _active = true;

            await UniTask.Delay(5000);

            if (_cancelClose.Token.IsCancellationRequested)
            {
                return;
            }
            Close();
        }
    }
}
