using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("XR Input")]
    public InputActionReference fireAction;

    [Header("Bullet")]
    public GameObject bulletPrefab;
    public Transform fireOrigin;
    public float bulletSpeed = 25f;
    public float bulletLifeTime = 5f;

    private float prevFireValue = 0f;

    private void OnEnable()
    {
        if (fireAction != null)
        {
            fireAction.action.Enable();
        }
    }

    private void OnDisable()
    {
        if (fireAction != null)
        {
            fireAction.action.Disable();
        }
    }

    private void Update()
    {
        if (fireAction == null || bulletPrefab == null || fireOrigin == null)
            return;

        float value = fireAction.action.ReadValue<float>();

        bool pressedNow = value > 0.5f;
        bool pressedBefore = prevFireValue > 0.5f;

        Debug.Log("fire value = " + value);

        if (pressedNow && !pressedBefore)
        {
            Fire();
        }

        prevFireValue = value;
    }

    private void Fire()
    {
        Debug.Log("Fire() called");

        GameObject bullet = Instantiate(
            bulletPrefab,
            fireOrigin.position,
            Quaternion.LookRotation(fireOrigin.forward, Vector3.up)
        );

        if (bullet == null)
        {
            Debug.LogError("Instantiate Fall，bullet is null！");
            return;
        }

        Debug.Log("Bullet spawned at " + bullet.transform.position);

        Rigidbody rb = bullet.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = fireOrigin.forward * bulletSpeed;
            Debug.Log("Set bullet velocity = " + rb.linearVelocity);
        }
        else
        {
            Debug.LogWarning("No Rigidbody");
        }

        Destroy(bullet, bulletLifeTime);
    }
}
