using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerRigController : MonoBehaviour
{
    [Header("XR References")]
    public Transform headTransform;

    [Header("Movement")]
    public float tunnelRadius = 5f;
    public float startSpeed = 5f;
    public float acceleration = 1f;
    public float maxSpeed = 40f;
    public float moveSpeed = 5f;

    [Header("Stats")]
    public int maxHealth = 100;
    public int currentHealth;
    public int score;

    [Header("UI")]
    public GameOverUI gameOverUI;   // 在 Inspector 里把 GameOverPanel 拖进来

    private float currentSpeed;
    private float forwardZ;
    private Vector2 offset;
    private bool isDead;

    // 统计
    private float distance;
    private float elapsedTime;

    public float CurrentSpeed => currentSpeed;
    public float Distance => distance;
    public float ElapsedTime => elapsedTime;

    private InputAction moveAction;

    private void Awake()
    {
        moveAction = new InputAction(
            name: "Move",
            type: InputActionType.Value,
            expectedControlType: "Vector2"
        );

        var composite = moveAction.AddCompositeBinding("2DVector");
        composite.With("Up", "<Keyboard>/i");
        composite.With("Down", "<Keyboard>/k");
        composite.With("Left", "<Keyboard>/j");
        composite.With("Right", "<Keyboard>/l");

        moveAction.AddBinding("<XRController>{RightHand}/primary2DAxis");
    }

    private void OnEnable()
    {
        moveAction.Enable();
    }

    private void OnDisable()
    {
        moveAction.Disable();
    }

    private void Start()
    {
        currentSpeed = startSpeed;
        currentHealth = maxHealth;

        forwardZ = transform.position.z;
        offset = new Vector2(transform.position.x, transform.position.y);

        distance = 0f;
        elapsedTime = 0f;
        isDead = false;
    }

    private void Update()
    {
        if (isDead) return;

        elapsedTime += Time.deltaTime;

        float oldZ = forwardZ;
        currentSpeed = Mathf.Min(currentSpeed + acceleration * Time.deltaTime, maxSpeed);
        forwardZ += currentSpeed * Time.deltaTime;
        distance += Mathf.Abs(forwardZ - oldZ);

        Vector2 move = moveAction.ReadValue<Vector2>();
        UpdateOffset(move);
        ApplyPosition();
        LockHeadToCenter();
    }

    private void UpdateOffset(Vector2 move)
    {
        if (move.sqrMagnitude < 1e-4f)
            return;

        move = move.normalized;
        offset += move * moveSpeed * Time.deltaTime;

        if (offset.magnitude > tunnelRadius)
        {
            offset = offset.normalized * tunnelRadius;
        }
    }

    private void ApplyPosition()
    {
        transform.position = new Vector3(offset.x, offset.y, forwardZ);
    }

    private void LockHeadToCenter()
    {
        if (headTransform == null) return;
        headTransform.localPosition = Vector3.zero;
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }

    public void ChangeHealth(int delta)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth + delta, 0, maxHealth);
        Debug.Log("HP: " + currentHealth);

        if (currentHealth <= 0)
        {
            HandleGameOver();
        }
    }

    public void HandleGameOver()
    {
        if (isDead) return;
        isDead = true;

        currentSpeed = 0f;

        // 先用 Inspector 里拖进来的引用
        GameOverUI ui = gameOverUI;

        // 如果没拖，兜底：包括 inactive 在内再找一遍
        if (ui == null)
        {
            ui = FindObjectOfType<GameOverUI>(true);  // true = 包括未激活对象
        }

        if (ui != null)
        {
            GameMode mode = GameMode.Endless;
            if (GameModeManager.Instance != null)
            {
                mode = GameModeManager.Instance.CurrentMode;
            }

            ui.Show(mode, score, Distance, ElapsedTime);
        }

        Debug.Log("Game Over");
    }
}
