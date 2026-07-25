using UnityEngine;

public class HostageEnemy : EnemyCharacter
{
    public async override void Interact()
    {
        await EnemyMessage.Instance.ShowMessageAsync(_characterName + "\r\n\nSorry Player, but your Hostage is in another dungeon.", transform.position, _messageOffset);
        PlayerInput.Instance.LockInput(true);
        UIManager.Instance.OpenEndGame(false);
    }

    public override string Damage(int damage, bool attack = false)
    {
        string log = base.Damage(damage, attack);

        if (!IsAlive)
        {
            PlayerInput.Instance.LockInput(true);
            UIManager.Instance.OpenEndGame(true);
        } 
        return log;
    }
}
