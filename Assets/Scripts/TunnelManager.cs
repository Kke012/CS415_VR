using System.Collections.Generic;
using UnityEngine;

public class TunnelManager : MonoBehaviour
{
    [Header("References")]
    public GameObject tunnelSegmentPrefab;
    public Transform player;

    [Header("Config")]
    public int initialSegments = 3;
    public float segmentLength = 30f;

    public int targetSegmentsThirtyMode = 30;

    private readonly Queue<Transform> segments = new Queue<Transform>();
    private float nextSpawnZ = 0f;
    private int segmentsPassed = 0;
    private bool thirtyModeFinished = false;

    private void Start()
    {
        segments.Clear();
        nextSpawnZ = 0f;
        segmentsPassed = 0;
        thirtyModeFinished = false;

        for (int i = 0; i < initialSegments; i++)
        {
            SpawnSegment();
        }
    }

    private void Update()
    {
        if (segments.Count == 0 || player == null)
            return;

        if (thirtyModeFinished &&
            GameModeManager.Instance != null &&
            GameModeManager.Instance.CurrentMode == GameMode.ThirtySegments)
        {
            return;
        }

        Transform first = segments.Peek();
        float firstEndZ = first.position.z + segmentLength;

        if (player.position.z > firstEndZ)
        {
            Transform old = segments.Dequeue();
            Destroy(old.gameObject);

            segmentsPassed++;
            SpawnSegment();

            TryHandleThirtyModeFinished();
        }
    }

    private void TryHandleThirtyModeFinished()
    {
        if (GameModeManager.Instance == null)
            return;
        if (GameModeManager.Instance.CurrentMode != GameMode.ThirtySegments)
            return;
        if (thirtyModeFinished)
            return;

        if (segmentsPassed >= targetSegmentsThirtyMode)
        {
            thirtyModeFinished = true;

            PlayerRigController playerRig = FindObjectOfType<PlayerRigController>();
            if (playerRig != null)
            {
                playerRig.HandleGameOver();
            }

            Debug.Log("Thirty-segment mode finished, total segments: " + segmentsPassed);
        }
    }

    private void SpawnSegment()
    {
        Vector3 pos = new Vector3(0f, 0f, nextSpawnZ);
        GameObject obj = Instantiate(tunnelSegmentPrefab, pos, Quaternion.identity, transform);
        segments.Enqueue(obj.transform);
        nextSpawnZ += segmentLength;
    }
}
