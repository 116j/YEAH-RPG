using System;
using UnityEngine;

public class MysteriousStuffEnemy : EnemyCharacter
{
    [SerializeField]
    GameObject _gatekeeper;

    public override void ApplliedSkill(Type skillType, RollResult skillResult)
    {
        if (skillType == typeof(DiversionSkill) && skillResult >= RollResult.Success)
        {
            EnemyMessage.Instance.Close();
            EnemyMessage.Instance.ShowMessage(_characterName + "\r\n\nOops!", transform.position, _messageOffset).Forget();
            _gatekeeper.SetActive(false);
        }
        else
        {
            Interact();
        }
    }

    public override void Interact()
    {
        EnemyMessage.Instance.Close();
        EnemyMessage.Instance.ShowMessage(_characterName + "\r\n\n...Leave me alone.", transform.position, _messageOffset).Forget();
    }

    public override void SetAttackable(bool attackable)
    {
        _attackable = false;
    }
}
