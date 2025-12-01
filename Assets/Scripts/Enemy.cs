using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int damageOnHit = 10;

    private void OnTriggerEnter(Collider other)
    {
        // 只关心玩家
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerRigController>();
        if (player == null)
            player = other.GetComponentInParent<PlayerRigController>();
        if (player == null) return;

        player.ChangeHealth(-damageOnHit);
    }
}
