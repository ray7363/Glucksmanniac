using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

public class GlucksmannController : MonoBehaviour
{
    [Header("Movement Settings")] 
    [SerializeField] private float moveSpeed;
    [SerializeField] private float groundAcceleration = 75f;
    [SerializeField] private float groundDeceleration = 60f;
    [SerializeField] private float airAcceleration = 35f;
    [SerializeField] private float airDeceleration = 15f;
    [SerializeField] private float turnAroundMultiplier = 2.2f;
    
    [Header("Jump and Gravity")]
    [SerializeField] private float jumpSpeed = 10f;
    [SerializeField] private float upwardsGravity = -32f;
    [SerializeField] private float fallingGravity = -48f;
    [SerializeField] private float maxFallSpeed = 28f;
    [SerializeField, Range(0f, 1f)] private float jumpCutMultiplier = 0.5f;
    
    [Header("Crouch Settings")]
    [SerializeField] private Vector3 originalScale = new Vector3(0.7f, 1f, 1f);
    [SerializeField] private Vector3 crouchScale = new Vector3(0.7f, 0.5f, 1f);
    [SerializeField] private float crouchTweenDuration = 0.12f;
    
    [Header("Misc")]
    [SerializeField] private float coyoteTime = 0.12f;
    [SerializeField] private float jumpBufferTime = 0.14f;
    [SerializeField] private float apexThreshold = 2.5f;
    [SerializeField, Range(0.1f, 1f)] private float apexGravityMultiplier = 0.55f;
    [SerializeField] private float longJumpForwardSpeed = 17f;
    [SerializeField] private float longJumpUpSpeed = 9.5f;
    [SerializeField] private float minLongJumpMoveInput = 0.5f;
    
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
  
    [Header("Particles")]
    [SerializeField] private ParticleSystem landingParticles;
    [SerializeField] private ParticleSystem jumpParticles;

    [Header("Combat")] 
    [SerializeField] private FalafelDamager falafelPrefab;
    [SerializeField] private FalafelDamager chargedFalafelPrefab;
    [SerializeField] private float chargeDuration;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxAimDistance = 100f;
    [SerializeField] private LayerMask aimLayerMask = ~0;
    [SerializeField] private float shootCooldown = 0.25f;
   
    [Header("Aiming & Cameras")]
    [SerializeField] private CinemachineCamera platformerCamera;
    [SerializeField] private CinemachineCamera aimCamera;
    [SerializeField] private Image crosshairImage;
    [SerializeField] private float crosshairFadeDuration;
    [SerializeField] private CinemachineImpulseSource shootImpulseSource;
    [SerializeField] private CinemachineImpulseSource chargeImpulseSource;
    [SerializeField] private float chargeRumbleInterval = 0.1f;

    [Header("Audio")] 
    [SerializeField] private AudioSource chargeSound;
    [SerializeField] private AudioClip enemyDeathVoiceClip;
    
    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Unlockable Actions")]
    [SerializeField] private bool canChargeShot;
    [SerializeField] private bool canLongJump;
    
    private Rigidbody rb;
    private PlayerInput pi;
    private Vector2 Move;
    private CinemachineOrbitalFollow platformerOrbit;
    private CinemachineOrbitalFollow aimOrbit;
    private bool isAiming;
    private float shootTimer;
    private bool wasGrounded;
    private bool isCharging;
    private float chargeTimer;
    private float chargeRumbleTimer;
    private bool jumpCutQueued;
    private float coyoteTimer;
    private float jumpBufferTimer;
    private bool isLongJumping;
    private bool isCrouching;
    private int loopStartSample;
    private int loopEndSample;
    
    private bool IsGrounded => Physics.CheckSphere(
        groundCheck.position, 
        groundCheckRadius, 
        groundLayer, 
        QueryTriggerInteraction.Ignore
    );
    
    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        pi = GetComponent<PlayerInput>();
        
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }
        
        platformerOrbit = platformerCamera.GetComponent<CinemachineOrbitalFollow>();
        aimOrbit = aimCamera.GetComponent<CinemachineOrbitalFollow>();
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        if (crosshairImage != null)
        {
            Color c = crosshairImage.color;
            c.a = 0f;
            crosshairImage.color = c;
            crosshairImage.gameObject.SetActive(false);
        }
    }
    
    private void FixedUpdate()
    {
        HandleMovement();
        HandleJumpAndGravity();
    }

    private void Update()
    {
        shootTimer -= Time.deltaTime;
        jumpBufferTimer -= Time.deltaTime;

        bool grounded = IsGrounded;
        if (grounded)
        {
            coyoteTimer = coyoteTime;
            if (!wasGrounded)
            {
                isLongJumping = false;
                landingParticles.Play();
            }
        }
        else
        {
            coyoteTimer -= Time.deltaTime;
        }

        if (isCharging)
        {
            if (!isAiming)
            {
                isCharging = false;
                chargeTimer = 0f;
                return;
            }

            chargeTimer += Time.deltaTime;
            if (chargeImpulseSource != null)
            {
                chargeRumbleTimer -= Time.deltaTime;
                if (chargeRumbleTimer <= 0f)
                {
                    chargeRumbleTimer = chargeRumbleInterval;
                    float chargePercent = Mathf.Clamp01(chargeTimer / chargeDuration);
                    Vector3 rumble = Random.insideUnitSphere * (0.04f * chargePercent);
                    chargeImpulseSource.GenerateImpulse(rumble);
                }
            }
        }
    }
    
    private void LateUpdate()
    {
        wasGrounded = IsGrounded;
    }
    
    private Vector3 GetCameraRelativeMoveDirection()
    {
        Vector3 moveDirection = new Vector3(Move.x, 0f, Move.y);
        if (cameraTransform != null)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();
            moveDirection = (camForward * Move.y) + (camRight * Move.x);
        }
        return Vector3.ClampMagnitude(moveDirection, 1f);
    }

    private void HandleMovement()
    {
        Vector3 moveDirection = GetCameraRelativeMoveDirection();
        Vector3 currentHorizontal = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 targetHorizontal = moveDirection * moveSpeed;

        bool grounded = IsGrounded;
        bool hasInput = moveDirection.sqrMagnitude > 0.01f;

        float accelRate;
        if (hasInput)
        {
            accelRate = grounded ? groundAcceleration : airAcceleration;

            if (currentHorizontal.sqrMagnitude > 0.5f &&
                Vector3.Dot(currentHorizontal.normalized, moveDirection.normalized) < -0.2f)
            {
                accelRate *= turnAroundMultiplier;
            }
        }
        else
        {
            accelRate = grounded ? groundDeceleration : airDeceleration;
        }

        if (isLongJumping && !grounded && currentHorizontal.magnitude > moveSpeed)
        {
            Vector3 steerForce = moveDirection * (airAcceleration * 0.6f * Time.fixedDeltaTime);
            currentHorizontal = Vector3.ClampMagnitude(currentHorizontal + steerForce, longJumpForwardSpeed);
        }
        else
        {
            currentHorizontal = Vector3.MoveTowards(currentHorizontal, targetHorizontal, accelRate * Time.fixedDeltaTime);
        }

        rb.linearVelocity = new Vector3(currentHorizontal.x, rb.linearVelocity.y, currentHorizontal.z);
    }

    private void HandleJumpAndGravity()
    {
        float verticalVelocity = rb.linearVelocity.y;
        Vector3 horizontalVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (jumpBufferTimer > 0f && coyoteTimer > 0f)
        {
            Vector3 moveDir = GetCameraRelativeMoveDirection();

            if (isCrouching && Move.magnitude >= minLongJumpMoveInput && moveDir.sqrMagnitude > 0.01f && canLongJump)
            {
                SetCrouching(false);
                verticalVelocity = longJumpUpSpeed;
                horizontalVelocity = moveDir.normalized * longJumpForwardSpeed;
                isLongJumping = true;
            }
            else
            {
                verticalVelocity = jumpSpeed;
                isLongJumping = false;
            }

            jumpParticles.Play();
            jumpBufferTimer = 0f;
            coyoteTimer = 0f;
            jumpCutQueued = false;
        }
        else if (!IsGrounded)
        {
            if (jumpCutQueued)
            {
                if (verticalVelocity > 0f && !isLongJumping)
                {
                    verticalVelocity *= jumpCutMultiplier;
                }
                jumpCutQueued = false;
            }

            float activeGravity = verticalVelocity > 0f ? upwardsGravity : fallingGravity;

            if (Mathf.Abs(verticalVelocity) < apexThreshold)
            {
                activeGravity *= apexGravityMultiplier;
            }

            verticalVelocity += activeGravity * Time.fixedDeltaTime;
            verticalVelocity = Mathf.Max(verticalVelocity, -maxFallSpeed);
        }

        rb.linearVelocity = new Vector3(horizontalVelocity.x, verticalVelocity, horizontalVelocity.z);
    }
    
    private void OnEnable()
    {
        pi.onActionTriggered += HandleActionTriggered;
        EnemyHP.OnAnyEnemyDeath += EnemyDeathEvents;
    }

    private void OnDisable()
    {
        pi.onActionTriggered -= HandleActionTriggered;
        EnemyHP.OnAnyEnemyDeath -= EnemyDeathEvents;
    }
    
    private void HandleActionTriggered(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                Move = context.ReadValue<Vector2>();
                break;

            case "Jump":
                if (context.performed)
                {
                    jumpBufferTimer = jumpBufferTime;
                }
                else if (context.canceled && rb.linearVelocity.y > 0f)
                {
                    jumpCutQueued = true;
                }
                break;

            case "Aim":
                if (context.performed)
                    SetAimMode(true);
                else if (context.canceled)
                {
                    SetAimMode(false);
                    isCharging = false;
                    chargeTimer = 0f;
                }
                break;

            case "Attack":
                if (!canChargeShot)
                {
                    if (context.performed && isAiming)
                        Shoot(falafelPrefab);
                }
                else
                {
                    if (context.started && isAiming && shootTimer <= 0f)
                    {
                        isCharging = true;
                        chargeTimer = 0f;
                    }
                    else if (context.canceled && isCharging)
                    {
                        bool isFullyCharged = chargeTimer >= chargeDuration && chargedFalafelPrefab != null;
                        FalafelDamager prefabToFire = isFullyCharged ? chargedFalafelPrefab : falafelPrefab;

                        isCharging = false;
                        chargeTimer = 0f;

                        if (isAiming)
                            Shoot(prefabToFire, isFullyCharged);
                    }
                }
                break;
            case "Crouch":
                if (context.performed)
                {
                    SetCrouching(true);
                }
                else if (context.canceled)
                {
                    SetCrouching(false);
                }
                break;
        }
    }


    private void Shoot(FalafelDamager prefabToSpawn, bool isCharged = false)
    {
        if (prefabToSpawn == null || firePoint == null || cameraTransform == null) return;
        if (shootTimer > 0f) return;

        shootTimer = shootCooldown;

        Ray aimRay = new Ray(cameraTransform.position, cameraTransform.forward);
        Vector3 targetPoint = aimRay.GetPoint(maxAimDistance);

        if (Physics.Raycast(aimRay, out RaycastHit hit, maxAimDistance, aimLayerMask, QueryTriggerInteraction.Ignore))
        {
            Vector3 toHit = hit.point - firePoint.position;
            if (Vector3.Dot(toHit, cameraTransform.forward) > 0f)
            {
                float distFromFirePoint = toHit.magnitude;
                targetPoint = distFromFirePoint < 1.5f 
                    ? firePoint.position + cameraTransform.forward * 1.5f 
                    : hit.point;
            }
        }

        Vector3 toTarget = targetPoint - firePoint.position;
        Vector3 shootDirection = toTarget.normalized;

        float safeSpawnOffset = Mathf.Min(0.6f, toTarget.magnitude * 0.5f);
        Vector3 spawnPosition = firePoint.position + shootDirection * safeSpawnOffset;

        FalafelDamager projectile = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        projectile.Launch(shootDirection);

        if (isCharged && chargeImpulseSource != null)
        {
            Vector3 heavyKick = new Vector3(Random.Range(-0.1f, 0.1f), 0.3f, -0.35f);
            chargeImpulseSource.GenerateImpulse(cameraTransform.TransformDirection(heavyKick));
        }
        else if (shootImpulseSource != null)
        {
            Vector3 randomKick = new Vector3(Random.Range(-0.05f, 0.05f), 0.15f, -0.15f);
            shootImpulseSource.GenerateImpulse(cameraTransform.TransformDirection(randomKick));
        }
    }

    private void SetCrouching(bool crouching)
    {
        isCrouching = crouching;
        transform.DOKill();
        Vector3 targetScale = isCrouching ? crouchScale : originalScale;
        transform.DOScale(targetScale, crouchTweenDuration).SetEase(isCrouching ? Ease.OutQuad : Ease.OutBack);
    }
    
    private void SetAimMode(bool aiming)
    {
        isAiming = aiming;

        if (isAiming && platformerOrbit != null && aimOrbit != null)
        {
            aimOrbit.HorizontalAxis.Value = platformerOrbit.HorizontalAxis.Value;
            aimOrbit.VerticalAxis.Value = platformerOrbit.VerticalAxis.Value;
        }

        aimCamera.Priority = isAiming ? 20 : 5;

        if (crosshairImage != null)
        {
            crosshairImage.DOKill();

            if (isAiming)
            {
                crosshairImage.gameObject.SetActive(true);
                crosshairImage.DOFade(1f, crosshairFadeDuration);
            }
            else
            {
                crosshairImage.DOFade(0f, crosshairFadeDuration).OnComplete(() =>
                {
                    crosshairImage.gameObject.SetActive(false);
                });
            }
        }
    }

    private void EnemyDeathEvents(EnemyHP deadEnemy)
    {
        SoundFXManager.instance.PlaySound(enemyDeathVoiceClip, transform);
    }
}
