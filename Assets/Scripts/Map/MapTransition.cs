using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Events;

public class MapTransition : MonoBehaviour
{
    [SerializeField]
    GameObject _nextMap;
    [SerializeField]
    GameObject _spawnPoint;
    [SerializeField]
    UnityEvent _onLevelEneter;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (BattleManager.Instance.GetCurrentState() == BattleState.Exploration && collision.CompareTag("Player"))
        {
            TransitionToMap().Forget();
        }
    }

    async UniTaskVoid TransitionToMap()
    {
        await FadeScreen.Instance.DarkenScreen(1);
        PopUpWindow.Instance.CloseMessage();
        EnemyMessage.Instance.Close();
        PlayerMovement.Instance.StopMovement();
        _nextMap.SetActive(true);
        PlayerInput.Instance.gameObject.transform.position = _spawnPoint.transform.position;
        gameObject.transform.parent.gameObject.SetActive(false);
        MapNavigation.Instance.UpdateTilemaps();
        NavigationMap.Instance.GenerateMap();
        PlayerMovement.Instance.UpdateCurrentCell();
        await FadeScreen.Instance.DarkenScreen(0);
        _onLevelEneter.Invoke();
    }
}
