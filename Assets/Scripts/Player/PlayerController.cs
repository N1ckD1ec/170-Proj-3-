using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] float maxSpeed = 5f;
    [SerializeField] float maxAimSpeed = 5f;
    [SerializeField] float fireRate = 0.2f;
    
    [SerializeField] RingGenerator ringGenerator;
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] GameObject firePoint;
    Camera cam;
    Vector2 ringCenter = Vector2.zero;
    PlayerStats playerStats;
    Rigidbody2D rb;
    float radius;
    float anglePosition;
    Vector2 moveInput;
    Vector2 aimInput = Vector2.zero;
    float currentAimAngle = 90f;
    float startingAngle = 90f;
    bool fireHeld;
    float nextFireTime;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        radius = ringGenerator.radius;
        anglePosition = startingAngle * Mathf.Deg2Rad;
        rb.position = GetPositionOnRing(anglePosition);
        playerStats = GetComponent<PlayerStats>();
        cam = Camera.main;
    }
    public void OnShoot(InputAction.CallbackContext context)
    {
        if(GameManager.Instance.gameState != GameState.PLAY)
            return;
        fireHeld = context.ReadValueAsButton();
    }
    public void OnMove(InputAction.CallbackContext context)
    {
        if(GameManager.Instance.gameState != GameState.PLAY)
            return;
        moveInput = context.ReadValue<Vector2>();
        if (context.control.device is Mouse)
        {
            moveInput = cam.ScreenToWorldPoint(moveInput);
        }
    }
    public void OnLook(InputAction.CallbackContext context)
    {
        if(GameManager.Instance.gameState != GameState.PLAY)
            return;
        aimInput = context.ReadValue<Vector2>();
        if (context.control.device is Mouse)
        {
            aimInput = Vector2.zero;
        }
    }
    void updateMovement(Vector2 joyPosition)
    {
        if (joyPosition.sqrMagnitude < 0.0001f) return;
        
        float targetAngle = GetAngleFromMousePosition(joyPosition);
        float currentAngle = GetAngleFromMousePosition(rb.position);
        float maxAngleStep = maxSpeed * Time.fixedDeltaTime / radius * Mathf.Rad2Deg;
        anglePosition = Mathf.MoveTowardsAngle(
            currentAngle * Mathf.Rad2Deg,
            targetAngle * Mathf.Rad2Deg,
            maxAngleStep) * Mathf.Deg2Rad;
        rb.MovePosition(GetPositionOnRing(anglePosition));
    }
    void updateRotation()
    {
        float maxAngleStep = maxAimSpeed * Time.fixedDeltaTime * Mathf.Rad2Deg;
        Vector2 directionToZero = Vector2.zero - rb.position;
        float angleLookingTowardsInput = aimInput.sqrMagnitude > 0.0001f
                                        ? Mathf.Atan2(aimInput.y, aimInput.x)
                                        : Mathf.Atan2(directionToZero.y, directionToZero.x);
        currentAimAngle = Mathf.MoveTowardsAngle(currentAimAngle, angleLookingTowardsInput * Mathf.Rad2Deg - 90f, maxAngleStep);
        rb.MoveRotation(currentAimAngle);
    }
    void fireBullet()
    {
        Vector2 dir = transform.up;
        GameObject bullet = Instantiate(bulletPrefab, firePoint.transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().Initilize(dir, playerStats.GetBulletDamage());
    }
    void Update()
    {
        if(GameManager.Instance.gameState != GameState.PLAY) return;
        if(!fireHeld || Time.time < nextFireTime) return;
        fireBullet();
        nextFireTime = Time.time + fireRate;
    }
    void FixedUpdate()
    {
        if(GameManager.Instance.gameState != GameState.PLAY)
            return;
        updateMovement(moveInput);
        updateRotation();
    }
    Vector2 GetPositionOnRing(float angle)
    {
        return radius * new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
    }
    float GetAngleFromMousePosition(Vector2 mousePos)
    {
        Vector2 dir = mousePos - ringCenter;
        return Mathf.Atan2(dir.y, dir.x);
    }
}
