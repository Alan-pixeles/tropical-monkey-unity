using System;
using UnityEngine;
using TropicalMonkey.Core;

namespace TropicalMonkey.Player
{
    /// <summary>
    /// Controlador 2.5D del mono protagonista estilo Donkey Kong Country: Tropical Freeze.
    /// Compatible con Unity 2022.3 LTS y Unity 6 LTS.
    /// Incluye movimiento con inercia, Coyote Time, Jump Buffering, salto variable,
    /// voltereta (botón B), lanzamiento en barriles cañón, balanceo en lianas y controles móviles.
    /// </summary>
    [RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider))]
    public class MonkeyController : MonoBehaviour
    {
        [Header("Movimiento Horizontal")]
        [SerializeField] private float maxSpeed = 9.5f;
        [SerializeField] private float groundAcceleration = 65f;
        [SerializeField] private float groundDeceleration = 75f;
        [SerializeField] private float airAcceleration = 42f;
        [SerializeField] private float airDeceleration = 22f;
        [SerializeField] private float turnSpeed = 16f;

        [Header("Salto y Gravedad")]
        [SerializeField] private float jumpForce = 14.5f;
        [SerializeField, Range(0.1f, 1f)] private float jumpCutMultiplier = 0.5f;
        [SerializeField] private float fallGravityMultiplier = 2.6f;
        [SerializeField] private float lowJumpGravityMultiplier = 2.1f;
        [SerializeField] private float maxFallSpeed = 24f;

        [Header("Voltereta / Ataque (Botón B)")]
        [SerializeField] private float rollSpeed = 15.5f;
        [SerializeField] private float rollDuration = 0.32f;
        [SerializeField] private float rollCooldown = 0.45f;

        [Header("Asistencias de Plataformas (Game Feel)")]
        [SerializeField] private float coyoteTime = 0.14f;
        [SerializeField] private float jumpBufferTime = 0.14f;

        [Header("Detección de Suelo y Caída")]
        [SerializeField] private Transform groundCheckPoint;
        [SerializeField] private float groundCheckRadius = 0.28f;
        [SerializeField] private LayerMask groundLayer = ~0;
        [SerializeField] private float fallDeathY = -10f;

        [Header("Daño e Invulnerabilidad")]
        [SerializeField] private float invulnerabilityDuration = 1.2f;
        [SerializeField] private Vector2 knockbackForce = new Vector2(6f, 9f);

        [Header("Referencias Visuales")]
        [SerializeField] private Transform visualModel;
        [SerializeField] private Animator animator;

        // Estado interno
        private Rigidbody _rb;
        private Collider _collider;
        private float _horizontalInput;
        private float _mobileHorizontalInput;
        private bool _isGrounded;
        private bool _isJumpHeld;
        private float _coyoteCounter;
        private float _jumpBufferCounter;
        private int _facingDirection = 1;

        // Voltereta
        private bool _isRolling;
        private float _rollTimer;
        private float _rollCooldownTimer;

        // Daño
        private float _invulnerabilityTimer;

        // Estados especiales (Barril / Liana)
        private bool _isInBarrel;
        private Action _barrelFireCallback;
        private Transform _attachedVinePivot;
        private float _vineReleaseCooldown;

        // Hashes de Animator
        private static readonly int AnimSpeed = Animator.StringToHash("Speed");
        private static readonly int AnimGrounded = Animator.StringToHash("IsGrounded");
        private static readonly int AnimVerticalVel = Animator.StringToHash("VerticalVelocity");

        public bool IsGrounded => _isGrounded;
        public bool IsRolling => _isRolling;
        public bool IsInBarrel => _isInBarrel;
        public bool IsOnVine => _attachedVinePivot != null;
        public int FacingDirection => _facingDirection;
        public bool CanGrabVine => _vineReleaseCooldown <= 0f && !_isInBarrel && _attachedVinePivot == null;

        private Vector3 Velocity
        {
            get
            {
#if UNITY_6000_0_OR_NEWER
                return _rb.linearVelocity;
#else
                return _rb.velocity;
#endif
            }
            set
            {
#if UNITY_6000_0_OR_NEWER
                _rb.linearVelocity = value;
#else
                _rb.velocity = value;
#endif
            }
        }

        private void Awake()
        {
            _rb = GetComponent<Rigidbody>();
            _collider = GetComponent<Collider>();
            ConfigureRigidbodyFor25D();
        }

        private void ConfigureRigidbodyFor25D()
        {
            _rb.useGravity = true;
            _rb.interpolation = RigidbodyInterpolation.Interpolate;
            _rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            _rb.constraints = RigidbodyConstraints.FreezePositionZ | RigidbodyConstraints.FreezeRotation;
        }

        private void Update()
        {
            ReadEditorKeyboardInput();

            if (_invulnerabilityTimer > 0f) _invulnerabilityTimer -= Time.deltaTime;
            if (_vineReleaseCooldown > 0f) _vineReleaseCooldown -= Time.deltaTime;
            if (_rollCooldownTimer > 0f) _rollCooldownTimer -= Time.deltaTime;

            if (_isInBarrel) return;

            if (_attachedVinePivot != null)
            {
                transform.position = new Vector3(_attachedVinePivot.position.x, _attachedVinePivot.position.y, 0f);
                return;
            }

            if (transform.position.y < fallDeathY)
            {
                if (GameManager.Instance != null)
                {
                    GameManager.Instance.RespawnPlayer(transform);
                }
                else
                {
                    transform.position = new Vector3(0f, 3f, 0f);
                    Velocity = Vector3.zero;
                }
                return;
            }

            CheckGround();
            UpdateTimers();
            UpdateVisualRotation();
            UpdateAnimator();
        }

        private void FixedUpdate()
        {
            if (_isInBarrel || _attachedVinePivot != null) return;

            if (_isRolling)
            {
                _rollTimer -= Time.fixedDeltaTime;
                Velocity = new Vector3(_facingDirection * rollSpeed, Velocity.y, 0f);
                if (visualModel != null)
                {
                    visualModel.Rotate(Vector3.right * (720f * Time.fixedDeltaTime), Space.Self);
                }
                if (_rollTimer <= 0f)
                {
                    _isRolling = false;
                }
            }
            else
            {
                ApplyHorizontalMovement();
            }

            TryExecuteJump();
            ApplyCustomGravity();
        }

        #region API Pública para Controles Táctiles (D-Pad, Botón A y Botón B)

        public void SetMobileMoveInput(float horizontalAxis)
        {
            _mobileHorizontalInput = Mathf.Clamp(horizontalAxis, -1f, 1f);
        }

        public void OnJumpButtonDown()
        {
            if (_isInBarrel)
            {
                _barrelFireCallback?.Invoke();
                return;
            }

            if (_attachedVinePivot != null)
            {
                ReleaseVineAndJump();
                return;
            }

            _jumpBufferCounter = jumpBufferTime;
            _isJumpHeld = true;
        }

        public void OnJumpButtonUp()
        {
            _isJumpHeld = false;
            ApplyJumpCut();
        }

        public void OnActionButtonBDown()
        {
            if (_isInBarrel)
            {
                _barrelFireCallback?.Invoke();
                return;
            }

            if (_attachedVinePivot != null) return;

            if (!_isRolling && _rollCooldownTimer <= 0f)
            {
                _isRolling = true;
                _rollTimer = rollDuration;
                _rollCooldownTimer = rollCooldown;
            }
        }

        #endregion

        #region Mecánicas Externas (Barriles, Lianas y Enemigos)

        public void EnterBarrel(Vector3 barrelCenter, Action fireCallback)
        {
            _isInBarrel = true;
            _isRolling = false;
            _barrelFireCallback = fireCallback;
            _rb.useGravity = false;
            _rb.isKinematic = true;
            _collider.enabled = false;
            transform.position = new Vector3(barrelCenter.x, barrelCenter.y, 0f);
            if (visualModel != null) visualModel.gameObject.SetActive(false);
        }

        public void LaunchFromBarrel(Vector3 exitPosition, Vector2 launchVelocity)
        {
            _isInBarrel = false;
            _barrelFireCallback = null;
            transform.position = new Vector3(exitPosition.x, exitPosition.y, 0f);
            _rb.isKinematic = false;
            _rb.useGravity = true;
            _collider.enabled = true;
            if (visualModel != null) visualModel.gameObject.SetActive(true);

            Velocity = new Vector3(launchVelocity.x, launchVelocity.y, 0f);
            _coyoteCounter = 0f;
            _jumpBufferCounter = 0f;

            if (Mathf.Abs(launchVelocity.x) > 0.1f)
            {
                _facingDirection = launchVelocity.x > 0 ? 1 : -1;
            }
        }

        public void AttachToVine(Transform vineHandle)
        {
            _attachedVinePivot = vineHandle;
            _isRolling = false;
            _rb.useGravity = false;
            _rb.isKinematic = true;
            Velocity = Vector3.zero;
        }

        private void ReleaseVineAndJump()
        {
            _attachedVinePivot = null;
            _vineReleaseCooldown = 0.4f;
            _rb.isKinematic = false;
            _rb.useGravity = true;

            float dir = Mathf.Abs(_horizontalInput) > 0.1f ? Mathf.Sign(_horizontalInput) : _facingDirection;
            Velocity = new Vector3(dir * (maxSpeed * 0.95f), jumpForce * 0.95f, 0f);
        }

        public void BounceFromEnemy(float bounceForce = 12.5f)
        {
            Velocity = new Vector3(Velocity.x, bounceForce, 0f);
            _coyoteCounter = 0f;
        }

        public void ReceiveEnemyHit(Vector3 enemyPosition)
        {
            if (_invulnerabilityTimer > 0f || _isInBarrel) return;

            _invulnerabilityTimer = invulnerabilityDuration;
            float pushDir = transform.position.x >= enemyPosition.x ? 1f : -1f;
            Velocity = new Vector3(pushDir * knockbackForce.x, knockbackForce.y, 0f);

            if (GameManager.Instance != null)
            {
                GameManager.Instance.TakeDamage(1, transform);
            }
        }

        #endregion

        private void ReadEditorKeyboardInput()
        {
            float keyboardInput = Input.GetAxisRaw("Horizontal");
            _horizontalInput = Mathf.Abs(_mobileHorizontalInput) > 0.05f
                ? _mobileHorizontalInput
                : keyboardInput;

            if (Input.GetButtonDown("Jump")) OnJumpButtonDown();
            if (Input.GetButtonUp("Jump")) OnJumpButtonUp();
            if (Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.K)) OnActionButtonBDown();
        }

        private void CheckGround()
        {
            Vector3 checkPos = groundCheckPoint != null
                ? groundCheckPoint.position
                : transform.position + Vector3.down * 0.55f;

            Collider[] hits = Physics.OverlapSphere(checkPos, groundCheckRadius, groundLayer, QueryTriggerInteraction.Ignore);
            _isGrounded = false;
            foreach (Collider hit in hits)
            {
                if (hit != _collider)
                {
                    _isGrounded = true;
                    break;
                }
            }
        }

        private void UpdateTimers()
        {
            if (_isGrounded) _coyoteCounter = coyoteTime;
            else _coyoteCounter -= Time.deltaTime;

            if (_jumpBufferCounter > 0f) _jumpBufferCounter -= Time.deltaTime;
        }

        private void ApplyHorizontalMovement()
        {
            float targetSpeed = _horizontalInput * maxSpeed;
            float currentVelX = Velocity.x;

            bool isAccelerating = Mathf.Abs(targetSpeed) > 0.01f;
            float accelRate = _isGrounded
                ? (isAccelerating ? groundAcceleration : groundDeceleration)
                : (isAccelerating ? airAcceleration : airDeceleration);

            float newVelX = Mathf.MoveTowards(currentVelX, targetSpeed, accelRate * Time.fixedDeltaTime);
            Velocity = new Vector3(newVelX, Velocity.y, 0f);

            if (Mathf.Abs(_horizontalInput) > 0.1f)
            {
                _facingDirection = _horizontalInput > 0 ? 1 : -1;
            }
        }

        private void TryExecuteJump()
        {
            if (_jumpBufferCounter > 0f && _coyoteCounter > 0f)
            {
                _isRolling = false;
                Velocity = new Vector3(Velocity.x, jumpForce, 0f);
                _coyoteCounter = 0f;
                _jumpBufferCounter = 0f;
            }
        }

        private void ApplyJumpCut()
        {
            if (Velocity.y > 0f)
            {
                Velocity = new Vector3(Velocity.x, Velocity.y * jumpCutMultiplier, 0f);
            }
        }

        private void ApplyCustomGravity()
        {
            Vector3 vel = Velocity;

            if (vel.y < 0f)
            {
                vel.y += Physics.gravity.y * (fallGravityMultiplier - 1f) * Time.fixedDeltaTime;
            }
            else if (vel.y > 0f && !_isJumpHeld)
            {
                vel.y += Physics.gravity.y * (lowJumpGravityMultiplier - 1f) * Time.fixedDeltaTime;
            }

            vel.y = Mathf.Max(vel.y, -maxFallSpeed);
            Velocity = vel;
        }

        private void UpdateVisualRotation()
        {
            if (visualModel == null || _isRolling) return;

            Quaternion targetRotation = Quaternion.Euler(0f, _facingDirection == 1 ? 90f : -90f, 0f);
            visualModel.localRotation = Quaternion.Slerp(
                visualModel.localRotation,
                targetRotation,
                turnSpeed * Time.deltaTime
            );
        }

        private void UpdateAnimator()
        {
            if (animator == null) return;

            animator.SetFloat(AnimSpeed, Mathf.Abs(Velocity.x) / maxSpeed);
            animator.SetBool(AnimGrounded, _isGrounded);
            animator.SetFloat(AnimVerticalVel, Velocity.y);
        }

        public void AssignSetupReferences(Transform model, Transform groundCheck)
        {
            visualModel = model;
            groundCheckPoint = groundCheck;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 checkPos = groundCheckPoint != null
                ? groundCheckPoint.position
                : transform.position + Vector3.down * 0.55f;

            Gizmos.color = _isGrounded ? Color.green : Color.red;
            Gizmos.DrawWireSphere(checkPos, groundCheckRadius);
        }
    }
}
