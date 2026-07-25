using UnityEngine;

public class GatekeeperTrigger : MonoBehaviour
{
    EnemyCharacter _character;

    bool _activated;

    private void Start()
    {
        _character = transform.parent.GetComponent<EnemyCharacter>();
    }

   public void SetActive(bool active)
    {
        _activated = !active; 
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (_character.IsAlive && _character.Attackable && collision.CompareTag("Player") && BattleManager.Instance.GetCurrentState() == BattleState.Exploration && !_activated && !PlayerCharacter.Instance.IsHiding)
        {
            _character.SetHostile(true);
            _character.Interact();
            _activated = true;
            BattleManager.Instance.StartBattle(true, transform.parent.gameObject.GetComponent<EnemyCharacter>());
        }
    }
}
