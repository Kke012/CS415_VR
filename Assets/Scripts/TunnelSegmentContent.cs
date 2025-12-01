using UnityEngine;

public class TunnelSegmentContent : MonoBehaviour
{
    [Header("Spawn Points (4)")]
    public Transform[] spawnPoints;

    [Header("Prefabs")]
    public GameObject healthPickupPrefab;
    public GameObject enemyPrefab;

    private void Start()
    {
        if (spawnPoints == null || spawnPoints.Length == 0) return;
        if (healthPickupPrefab == null || enemyPrefab == null) return;

        // 随机选择一个点刷回血
        int healIndex = Random.Range(0, spawnPoints.Length);
        SpawnAt(healthPickupPrefab, spawnPoints[healIndex]);

        // 从剩下的 3 个里选一个刷敌人
        int enemyIndex;
        do
        {
            enemyIndex = Random.Range(0, spawnPoints.Length);
        } while (enemyIndex == healIndex);

        SpawnAt(enemyPrefab, spawnPoints[enemyIndex]);
    }

    private void SpawnAt(GameObject prefab, Transform point)
    {
        Instantiate(prefab, point.position, point.rotation, transform);
    }
}
