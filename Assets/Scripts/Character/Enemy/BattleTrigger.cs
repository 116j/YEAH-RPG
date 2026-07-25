using UnityEngine;

public class BattleTrigger : MonoBehaviour
{
    EnemyCharacter _character;

    bool _activated;

    private void Start()
    {
        _character = transform.parent.GetComponent<EnemyCharacter>();
    }

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && PlayerCharacter.Instance.FoulBreath)
        {
            _character.ChangeReactionAdditional(-2);
        }
        if (_character.IsAlive && collision.CompareTag("Player") && _character.Hostile && BattleManager.Instance.GetCurrentState() == BattleState.Exploration && !_activated && !PlayerCharacter.Instance.IsHiding)
        {
            _activated = true;
            _character.Interact();
            BattleManager.Instance.StartBattle(true, transform.parent.gameObject.GetComponent<EnemyCharacter>());
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && PlayerCharacter.Instance.FoulBreath)
        {
            _character.ChangeReactionAdditional(2);
        }
    }

    public void SetActive(bool active)
    {
        _activated = !active;
    }
}
