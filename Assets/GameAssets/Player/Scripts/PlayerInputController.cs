using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    private Controls _controls;

    [Header(" -= Variables =- ")]
    public float moveSpeed;
    public float spinSpeedMod;
    public float tossPower;
    public float tossSpinSpeed;
    public float IFrame_InvulnTimer;
    public float IFrame_BlinkTimer;
    public float KnockbackForce;

    [Header(" -= Links =- ")]
    [Space(10)]
    [SerializeField] private GameObject _linePrefab;

    private float _moveDir;
    private float _tossStrength;
    private Coroutine _tossCoroutineVar;
    private Coroutine _flipCoroutineVar;
    private GameObject _lineObjVar;
    private bool _isFacingRight;
    private bool _isMovementEnabled;
    private bool _isTossInProgress;
    private bool _isGrounded;
    private bool _isTossAvailable;

    private Rigidbody2D _rigidBody;
    private BoxCollider2D _feetCollider;
    private PlayerAnimationController _animation;
    private PlayerEntity _entity;

    void Awake()
    {
        _controls = new Controls();

        _rigidBody = GetComponent<Rigidbody2D>();
        _rigidBody.freezeRotation = true;
        _feetCollider = GetComponent<BoxCollider2D>();
        _animation = GetComponent<PlayerAnimationController>();
        _entity = GetComponent<PlayerEntity>();

        _isFacingRight = true;
        _isMovementEnabled = true;
        _isTossInProgress = false;
        _isGrounded = true;
        _isTossAvailable = false;
    }

    void OnEnable()
    {
        _controls.Enable();

        _controls.Keyboard.Movement.performed += OnMovementPerformed;
        _controls.Keyboard.Movement.canceled += OnMovementPerformed;
        _controls.Mouse.LMB.performed += OnLMBPerformed;
        _controls.Mouse.LMB.canceled += OnLMBPerformed;
        _controls.Mouse.RMB.performed += OnRMBPerformed;
    }

    void OnDisable()
    {
        _controls.Keyboard.Movement.performed -= OnMovementPerformed;
        _controls.Keyboard.Movement.canceled -= OnMovementPerformed;
        _controls.Mouse.LMB.performed -= OnLMBPerformed;
        _controls.Mouse.LMB.canceled -= OnLMBPerformed;
        _controls.Mouse.RMB.performed -= OnRMBPerformed;

        _controls.Disable();
    }

    private void OnMovementPerformed(InputAction.CallbackContext ctx)
    {
        _moveDir = ctx.ReadValue<float>();
    }

    private void MoveCharacter()
    {
        if (_isMovementEnabled && _isGrounded)
        {
            _rigidBody.velocity = new Vector2(_moveDir * moveSpeed, _rigidBody.velocity.y);

            if (_moveDir != 0f)
            {
                _animation.PlayAnimation(AnimState.Walk);
            }
            else
            {
                _animation.PlayAnimation(AnimState.Idle);
            }

            if ((_isFacingRight && _moveDir < 0f) || (!_isFacingRight && _moveDir > 0f))
            {
                _isFacingRight = !_isFacingRight;
                if (_flipCoroutineVar != null)
                {
                    StopCoroutine(_flipCoroutineVar);
                }
                _flipCoroutineVar = StartCoroutine(FlipCoroutine());
            }
        }
        else
        {
            if (_isGrounded)
            {
                _rigidBody.velocity = new Vector2(0f, _rigidBody.velocity.y); // i think this is unnecessary
            }
        }
    }

    private IEnumerator FlipCoroutine()
    {
        float direction = _isFacingRight ? -1f : 1f;
        float i = transform.rotation.y;
        while (true)
        {
            transform.rotation = Quaternion.Euler(0f, Mathf.Lerp(0f, 180f, i), 0f); // this leaves character not perfectly flipped but works
            i += direction * Time.deltaTime * spinSpeedMod;
            if (i < 0f || i > 1f)
            {
                break;
            }
            yield return null;
        }
    }

    private void OnLMBPerformed(InputAction.CallbackContext ctx)
    {
        if (_entity.isAlive && _isTossAvailable)
        {
            if (ctx.performed)
            {
                if (!_isTossInProgress)
                {
                    _isTossInProgress = true;
                    _isMovementEnabled = false;
                    _animation.PlayAnimation(AnimState.Toss);

                    _lineObjVar = Instantiate(_linePrefab, Vector3.zero, Quaternion.identity);

                    _tossCoroutineVar = StartCoroutine(TossCoroutine());
                }
            }
            if (ctx.canceled)
            {
                if (_isTossInProgress)
                {
                    StopCoroutine(_tossCoroutineVar);
                    _isTossInProgress = false;
                    DisablePlayer();
                    Vector2 tossDir = Camera.main.ScreenToWorldPoint(_controls.Mouse.MousePos.ReadValue<Vector2>()) - transform.position;
                    _rigidBody.velocity = _tossStrength * tossPower * tossDir.normalized;
                    _rigidBody.AddTorque(tossSpinSpeed);
                    Destroy(_lineObjVar);
                }
            }
        }
    }

    private IEnumerator TossCoroutine()
    {
        LineRenderer lineRenderer = _lineObjVar.GetComponent<LineRenderer>();
        lineRenderer.SetPosition(0, transform.position);
        _tossStrength = 0f;
        while (true)
        {
            lineRenderer.SetPosition(0, transform.position);
            lineRenderer.SetPosition(1, Camera.main.ScreenToWorldPoint(_controls.Mouse.MousePos.ReadValue<Vector2>()));
            if (_tossStrength < 1.5f)
            {
                _tossStrength += Time.deltaTime;
            }
            if (!_isTossInProgress)
            {
                break;  // failsafe?
            }
            yield return null;
        }
    }

    private void OnRMBPerformed(InputAction.CallbackContext ctx)
    {
        if (_entity.isAlive)
        {
            if (_isTossInProgress)
            {
                StopCoroutine(_tossCoroutineVar);
                _isTossInProgress = false;
                _isMovementEnabled = true;
                _animation.PlayAnimation(AnimState.Idle);
                Destroy(_lineObjVar);
            }
            else
            {
                if (!_isGrounded)
                {
                    RecoverPlayer();
                }
            }
        }
    }

    private void DisablePlayer()
    {
        _isGrounded = false;
        _isMovementEnabled = false;
        _animation.PlayAnimation(AnimState.Airborn);
        _feetCollider.enabled = false;
        _rigidBody.freezeRotation = false;
    }

    private void RecoverPlayer()
    {
        _isGrounded = true;
        _isMovementEnabled = true;
        _rigidBody.SetRotation(0f);
        _rigidBody.freezeRotation = true;
        _rigidBody.position += Vector2.up;
        _feetCollider.enabled = true;
        _animation.PlayAnimation(AnimState.Idle);
    }

    public void EnableToss()
    {
        _isTossAvailable = true;
    }

    public void Knockback(bool toRight)
    {
        StartCoroutine(DamageCoroutine(toRight));
    }

    private IEnumerator DamageCoroutine(bool toRight)
    {
        _entity.isAlive = false;
        DisablePlayer();

        _rigidBody.velocity = new Vector2(toRight ? 1f : -1f, 2f).normalized * KnockbackForce;
        _rigidBody.AddTorque(tossSpinSpeed * 1.5f);

        List<SpriteRenderer> children = new List<SpriteRenderer>();
        for (int i = 0; i < 5; ++i)
        {
            children.Add(transform.GetChild(i).GetComponent<SpriteRenderer>());
        }
        float blinkCounter = 0f;
        bool visible = true;
        float totalCounter = 0f;
        while (totalCounter < IFrame_InvulnTimer)
        {
            if (blinkCounter > IFrame_BlinkTimer)
            {
                visible = !visible;
                foreach (SpriteRenderer child in children)
                {
                    child.color = new Color(1, 1, 1, visible ? 1 : 0);
                }
                blinkCounter = 0f;
            }
            blinkCounter += Time.deltaTime;
            totalCounter += Time.deltaTime;
            yield return null;
        }
        foreach (SpriteRenderer child in children)
        {
            child.color = new Color(1, 1, 1, 1);
        }
        RecoverPlayer();
        _entity.isAlive = true;
    }

    void FixedUpdate()
    {
        if (_entity.isAlive)
        {
            MoveCharacter();
        }
    }
}
