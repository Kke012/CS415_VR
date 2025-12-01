using UnityEngine;

public class EndWall : MonoBehaviour
{
    [Header("Config")]
    public float safeAngleWidth = 60f;
    public float rotateSpeed = 30f;
    public float wallRadius = 5f;
    public int sectorSegments = 20;

    [Header("Visual (Optional)")]
    public LineRenderer safeLineLeft;
    public LineRenderer safeLineRight;

    [Header("Visual Sector")]
    public MeshFilter safeSectorMeshFilter;

    private float safeCenterAngle;
    private bool triggered = false;

    private void Start()
    {
        safeCenterAngle = Random.Range(0f, 360f);
        if (Random.value < 0.5f) rotateSpeed = -rotateSpeed;

        DrawSafeLines();
        GenerateSafeSector();
    }

    private void Update()
    {
        transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime, Space.Self);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;

        triggered = true;

        var player = other.GetComponent<PlayerRigController>();
        if (player == null) player = other.GetComponentInParent<PlayerRigController>();
        if (player == null) return;

        Vector3 localPos = transform.InverseTransformPoint(player.transform.position);
        float angle = Mathf.Atan2(localPos.y, localPos.x) * Mathf.Rad2Deg;
        if (angle < 0) angle += 360f;

        float halfWidth = safeAngleWidth * 0.5f;
        float delta = Mathf.DeltaAngle(safeCenterAngle, angle);

        if (Mathf.Abs(delta) <= halfWidth)
        {
            player.AddScore(10);
            Debug.Log($"PASS SAFE: angle={angle:F1}, center={safeCenterAngle:F1}");
        }
        else
        {
            player.ChangeHealth(-10);
            Debug.Log($"HIT WALL: angle={angle:F1}, center={safeCenterAngle:F1}");
        }
    }

    private void DrawSafeLines()
    {
        if (safeLineLeft == null || safeLineRight == null) return;

        float half = safeAngleWidth * 0.5f;
        float leftRad = (safeCenterAngle + half) * Mathf.Deg2Rad;
        float rightRad = (safeCenterAngle - half) * Mathf.Deg2Rad;

        Vector3 leftDir = new Vector3(Mathf.Cos(leftRad), Mathf.Sin(leftRad), 0f);
        Vector3 rightDir = new Vector3(Mathf.Cos(rightRad), Mathf.Sin(rightRad), 0f);

        safeLineLeft.useWorldSpace = false;
        safeLineLeft.positionCount = 2;
        safeLineLeft.SetPosition(0, Vector3.zero);
        safeLineLeft.SetPosition(1, leftDir * wallRadius);

        safeLineRight.useWorldSpace = false;
        safeLineRight.positionCount = 2;
        safeLineRight.SetPosition(0, Vector3.zero);
        safeLineRight.SetPosition(1, rightDir * wallRadius);
    }

    private void GenerateSafeSector()
    {
        if (safeSectorMeshFilter == null)
        {
            Debug.LogWarning("EndWall: SafeSectorMeshFilter is not assigned.");
            return;
        }

        Mesh mesh = new Mesh();
        mesh.name = "SafeSectorMesh";

        int vertCount = sectorSegments + 2;
        Vector3[] vertices = new Vector3[vertCount];
        int[] triangles = new int[sectorSegments * 3];
        Vector2[] uvs = new Vector2[vertCount];

        vertices[0] = Vector3.zero;
        uvs[0] = new Vector2(0.5f, 0.5f);

        float half = safeAngleWidth * 0.5f;
        float startAngle = (safeCenterAngle - half) * Mathf.Deg2Rad;
        float endAngle = (safeCenterAngle + half) * Mathf.Deg2Rad;
        float step = (endAngle - startAngle) / sectorSegments;

        for (int i = 0; i <= sectorSegments; i++)
        {
            float a = startAngle + step * i;
            float x = Mathf.Cos(a) * wallRadius;
            float y = Mathf.Sin(a) * wallRadius;

            vertices[i + 1] = new Vector3(x, y, 0f);
            uvs[i + 1] = new Vector2((x / wallRadius + 1f) * 0.5f,
                                     (y / wallRadius + 1f) * 0.5f);
        }

        for (int i = 0; i < sectorSegments; i++)
        {
            int triIndex = i * 3;
            triangles[triIndex] = 0;
            triangles[triIndex + 1] = i + 1;
            triangles[triIndex + 2] = i + 2;
        }

        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.uv = uvs;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        safeSectorMeshFilter.sharedMesh = mesh;

        Debug.Log("EndWall: Safe sector mesh generated.");
    }
}
