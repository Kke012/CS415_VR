using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 5f;

    private void Start()
    {
        // 保险：飞一段时间后自动销毁
        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // 以后你做敌人时，只要给敌人加 Tag "Enemy"
        if (other.CompareTag("Enemy"))
        {
            var player = FindObjectOfType<PlayerRigController>();
            if (player != null)
            {
                player.AddScore(20);   // 打死敌人 +20 分
            }

            Destroy(other.gameObject);  // 销毁敌人
            Destroy(gameObject);        // 销毁子弹
            return;
        }

        // 撞到任何不是玩家的东西（墙、管道等），直接销毁子弹
        if (!other.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
