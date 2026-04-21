using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShipController : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 10;
    int currentHealth;

    [Header("Refs")]
    public RailRunner runner;
    public Transform visual; // mesh child for banking (optional)

    [Header("Movement Box (relative to runner)")]
    public float boxWidth = 12f;
    public float boxHeight = 6f;
    public float strafeSpeed = 18f;

    [Header("Feel")]
    public float bankAngle = 35f;
    public float bankSpeed = 10f;
    public float followLerp = 12f;

    [Header("Combat")]
    public GameObject laserPrefab;
    public Transform firePoint;
    public float fireRate = 10f;

    float fireCooldown;

    [Header("Speed (Boost/Brake)")]
    public float boostMultiplier = 1.8f;
    public float brakeMultiplier = 0.55f;
    public float boostTapBonus = 0.8f;
    public float boostTapDuration = 0.25f;
    float boostTapTimer = 0f;

    [Header("Barrel Roll")]
    public float rollDuration = 0.35f;
    public float rollCooldown = 0.15f;

    bool isRolling = false;
    float rollTimer = 0f;
    float rollDir = 0f;   // -1 = left, +1 = right
    float cooldownTimer = 0f;

    [Header("Aiming")]
    public Camera followCamera;
    public float aimDistance = 2000f;

    [Header("UI")]
    public RectTransform crosshairUI;
    public float crosshairRangeX = 200f;
    public float crosshairRangeY = 100f;

    Vector2 offset;       // x,y offset in runner local space
    Vector2 moveInput;    // cached per-frame

    void Start()
    {
        if (visual == null) visual = transform;
        currentHealth = maxHealth;
    }

    void Update()
    {
        if (runner == null) return;

        // 1) Read inputs once
        ReadKeyboardInput();

        // 2) Systems
        HandleRollInput();
        HandleSpeed();
        HandleShooting();
        HandleMovement();
        HandleVisuals();
        UpdateCrosshair();
    }

    void UpdateCrosshair()
    {
        if (crosshairUI == null) return;

        float x = (offset.x / boxWidth) * crosshairRangeX;
        float y = (offset.y / boxHeight) * crosshairRangeY;

        crosshairUI.anchoredPosition = new Vector2(x, y);
    }

    void ReadKeyboardInput()
    {
        moveInput = Vector2.zero;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.aKey.isPressed || kb.leftArrowKey.isPressed) moveInput.x -= 1;
        if (kb.dKey.isPressed || kb.rightArrowKey.isPressed) moveInput.x += 1;
        if (kb.sKey.isPressed || kb.downArrowKey.isPressed) moveInput.y -= 1;
        if (kb.wKey.isPressed || kb.upArrowKey.isPressed) moveInput.y += 1;

        moveInput = Vector2.ClampMagnitude(moveInput, 1f);

        // NOTE: You had E doing BOTH roll-right and tap-boost.
        // Pick one. Here: tap boost on R instead of E.
        if (kb.rKey.wasPressedThisFrame)
            boostTapTimer = boostTapDuration;
    }

    void HandleRollInput()
    {
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (!isRolling && cooldownTimer <= 0f)
        {
            if (kb.qKey.wasPressedThisFrame) StartRoll(+1f);     // left roll
            else if (kb.eKey.wasPressedThisFrame) StartRoll(-1f); // right roll
        }
    }

    void HandleSpeed()
    {
        var kb = Keyboard.current;
        bool boostHeld = kb != null && (kb.leftShiftKey.isPressed || kb.rightShiftKey.isPressed);
        bool brakeHeld = kb != null && (kb.leftCtrlKey.isPressed || kb.rightCtrlKey.isPressed);

        if (boostTapTimer > 0f)
            boostTapTimer -= Time.deltaTime;

        float baseSpeed = runner.GetBaseSpeed();
        float target = baseSpeed;

        if (boostHeld) target = baseSpeed * boostMultiplier;
        if (brakeHeld) target = baseSpeed * brakeMultiplier;

        if (boostTapTimer > 0f) target *= (1f + boostTapBonus);

        runner.SetTargetSpeed(target);

        // Debug spam control is good — keep it optional
        //if (Time.frameCount % 30 == 0)
        //    Debug.Log($"Speed: {runner.currentSpeed:F1}");
    }

    void HandleShooting()
    {
        fireCooldown -= Time.deltaTime;

        var kb = Keyboard.current;
        if (kb == null) return;

        if (kb.spaceKey.isPressed && fireCooldown <= 0f)
        {
            Shoot();
            fireCooldown = 1f / fireRate;
        }
    }

    void HandleMovement()
    {
        float x = moveInput.x;
        float y = moveInput.y;

        offset.x += x * strafeSpeed * Time.deltaTime;
        offset.y += y * strafeSpeed * Time.deltaTime;

        offset.x = Mathf.Clamp(offset.x, -boxWidth, boxWidth);
        offset.y = Mathf.Clamp(offset.y, -boxHeight, boxHeight);

        Vector3 desiredPos =
            runner.transform.position +
            runner.transform.right * offset.x +
            runner.transform.up * offset.y;

        transform.position = Vector3.Lerp(transform.position, desiredPos, followLerp * Time.deltaTime);
        transform.rotation = Quaternion.Lerp(transform.rotation, runner.transform.rotation, followLerp * Time.deltaTime);
    }

    void HandleVisuals()
    {
        float bankZ = -moveInput.x * bankAngle;

        if (isRolling)
        {
            rollTimer += Time.deltaTime;
            float t = Mathf.Clamp01(rollTimer / rollDuration);

            float rollZ = rollDir * (t * 360f);
            visual.localRotation = Quaternion.Euler(0f, 0f, bankZ + rollZ);

            if (t >= 1f)
            {
                isRolling = false;
                rollTimer = 0f;
                rollDir = 0f;
                cooldownTimer = rollCooldown;
            }
        }
        else
        {
            Quaternion bank = Quaternion.Euler(0f, 0f, bankZ);
            visual.localRotation = Quaternion.Slerp(visual.localRotation, bank, bankSpeed * Time.deltaTime);
        }
    }

    void Shoot()
    {
        if (laserPrefab == null || firePoint == null) return;

        Vector3 targetPoint;

        if (followCamera != null)
        {
            Vector3 screenPoint;

            if (crosshairUI != null)
                screenPoint = crosshairUI.position;
            else
                screenPoint = new Vector3(Screen.width * 0.5f, Screen.height * 0.5f, 0f);

            Ray ray = followCamera.ScreenPointToRay(screenPoint);

            if (Physics.Raycast(ray, out RaycastHit hit, aimDistance))
            {
                targetPoint = hit.point;
            }
            else
            {
                targetPoint = ray.origin + ray.direction * aimDistance;
            }
        }
        else
        {
            targetPoint = firePoint.position + firePoint.forward * aimDistance;
        }

        Vector3 shootDir = (targetPoint - firePoint.position).normalized;
        Quaternion shootRot = Quaternion.LookRotation(shootDir);

        Instantiate(laserPrefab, firePoint.position, shootRot);
    }

    void StartRoll(float direction)
    {
        isRolling = true;
        rollTimer = 0f;
        rollDir = Mathf.Sign(direction);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Player hit enemy trigger");
            TakeDamage(10);
            Destroy(other.gameObject);
        }
    }

    void TakeDamage(int amount)
    {
        currentHealth -= amount;

        Debug.Log("Player health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Player died");

        // For now just destroy the ship
        Destroy(gameObject);
    }
}