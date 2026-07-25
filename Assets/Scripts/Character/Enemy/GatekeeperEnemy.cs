using System;
using UnityEngine;

public class GatekeeperEnemy : EnemyCharacter
{
    [SerializeField]
    GatekeeperTrigger _triggerBattle;

    Vector3 _guardPoint;

    protected override void Start()
    {
        base.Start();
        _guardPoint = transform.position;
    }

    public override void ApplliedSkill(Type skillType, RollResult skillResult)
    {
        if (skillType == typeof(NegociationSkill))
        {
            if (skillResult >= RollResult.Success)
            {
                EnemyMessage.Instance.Close();
                EnemyMessage.Instance.ShowMessage(_characterName + "\r\n\nOkay, pass...", transform.position, _messageOffset).Forget();
                _triggerBattle.SetActive(false);
                BattleManager.Instance.EndBattle();
            }
        }
    }

    public override void Interact()
    {
        EnemyMessage.Instance.Close();
        EnemyMessage.Instance.ShowMessage(_characterName + (_hostile ? "\r\n\nYou've made your last mistake, pal!" : "\r\n\nNo entry!"), transform.position, _messageOffset).Forget();
    }

    public override void SetHostile(bool hostile)
    {
        base.SetHostile(hostile);
        _triggerBattle.SetActive(hostile);
    }

    public void SetGuardPosition()
    {
        if (IsAlive)
        {
            transform.position = _guardPoint;
        }
    }
}