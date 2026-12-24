using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using DG.Tweening;

public class GlucksmannController : MonoBehaviour
{
    [Header("Glucksmann Settings")] 
    [SerializeField] private float moveSpeed;
    [SerializeField] private float jumpSpeed;
    [SerializeField] private float upwardsGravity;
    [SerializeField] private float fallingGravity;
    [SerializeField] private float shootCooldown = 0.15f;
    
    [Header("References")]
    [SerializeField] private Transform cameraTransform;
  
    [Header("Particles")]
    [SerializeField] private ParticleSystem landingParticles;
    [SerializeField] private ParticleSystem jumpParticles;

    [Header("Combat")] 
    [SerializeField] private FalafelDamager falafelPrefab;
    [SerializeField] private FalafelDamager chargedFalafelPrefab;
    [SerializeField] private bool canChargeShot;
    [SerializeField] private float chargeDuration;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float maxAimDistance = 100f;
    [SerializeField] private LayerMask aimLayerMask = ~0;
   
    [Header("Aiming & Cameras")]
    [SerializeField] private CinemachineCamera platformerCamera;
    [SerializeField] private CinemachineCamera aimCamera;
    [SerializeField] private Image crosshairImage;
    [SerializeField] private float crosshairFadeDuration;
    [SerializeField] private CinemachineImpulseSource shootImpulseSource;
    [SerializeField] private CinemachineImpulseSource chargeImpulseSource;
    [SerializeField] private float chargeRumbleInterval = 0.1f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.25f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody rb;
    private PlayerInput pi;
    private Vector2 Move;
    private bool jumpQueued;
    private CinemachineOrbitalFollow platformerOrbit;
    private CinemachineOrbitalFollow aimOrbit;
    private bool isAiming;
    private float shootTimer;
    private bool wasGrounded;
    private bool isCharging;
    private float chargeTimer;
    private float chargeRumbleTimer;
    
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
        if (IsGrounded && !wasGrounded)
            landingParticles.Play();
        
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
    
    private void HandleMovement()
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

        Vector3 targetVelocity = moveDirection * moveSpeed;
        rb.linearVelocity = new Vector3(targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);
    }


    private void HandleJumpAndGravity()
    {
        float verticalVelocity = rb.linearVelocity.y;

        if (jumpQueued)
        {
            verticalVelocity = jumpSpeed;
            jumpParticles.Play();
            jumpQueued = false;
        }
        else if (!IsGrounded)
        {
            float activeGravity = verticalVelocity > 0f ? upwardsGravity : fallingGravity;
            verticalVelocity += activeGravity * Time.fixedDeltaTime;
        }

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, verticalVelocity, rb.linearVelocity.z);
    }
    
    private void OnEnable()
    {
        pi.onActionTriggered += HandleActionTriggered;
    }

    private void OnDisable()
    {
        pi.onActionTriggered -= HandleActionTriggered;
    }
    
    private void HandleActionTriggered(InputAction.CallbackContext context)
    {
        switch (context.action.name)
        {
            case "Move":
                Move = context.ReadValue<Vector2>();
                break;

            case "Jump":
                if (context.performed && IsGrounded)
                    jumpQueued = true;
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
}
