using UnityEngine;

public class HealthPickup : MonoBehaviour
{
    public int healAmount = 20;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        var player = other.GetComponent<PlayerRigController>();
        if (player == null)
            player = other.GetComponentInParent<PlayerRigController>();
        if (player == null) return;

        player.ChangeHealth(healAmount);
        Destroy(gameObject);
    }
}
