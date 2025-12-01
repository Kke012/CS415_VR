using UnityEngine;

public class EnemyDamage : MonoBehaviour
{
    [Header("Damage")]
    public int damageAmount = 10;
    public bool destroyOnHit = false;

    private void OnTriggerEnter(Collider other)
    {
        PlayerRigController player = other.GetComponentInParent<PlayerRigController>();
        if (player != null)
        {
            player.ChangeHealth(-damageAmount);
            Debug.Log($"Enemy hit player, -{damageAmount} HP");

            if (destroyOnHit)
            {
                Destroy(gameObject);
            }
        }
    }
}
