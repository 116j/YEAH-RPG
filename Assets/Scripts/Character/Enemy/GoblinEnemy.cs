using UnityEngine;

public class GoblinEnemy : EnemyCharacter
{
    public override void Interact()
    {
        EnemyMessage.Instance.Close();
        EnemyMessage.Instance.ShowMessage(_characterName + "\r\n\nRawlf, get lost!", transform.position, _messageOffset).Forget();
    }
}
