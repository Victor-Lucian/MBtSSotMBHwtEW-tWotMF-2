using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(TouchingDirections))]
public class Movement : MonoBehaviour
{
    public float walkSpeed = 5f;
    public float jumpImpulse = 10f;
    public Vector2 moveInput;
    TouchingDirections touchingDirections;

    private Transform transform;

    [SerializeField] private bool _isMoving = false;
    [SerializeField] private bool _movingLeft = false;
    [SerializeField] private bool _movingRight = false;
    [SerializeField] private bool _isDashing = false;
    [SerializeField] private bool _isJumping = false;

    public bool canDash = true;
    public bool isInvincible = false;
    private float dashingPower = 7f;
    private float dashingTime = 0.1f;
    [SerializeField] private float dashingCooldown = 0.5f;

    public float jumpCount = 0;

    [SerializeField] private TrailRenderer tr;

    public bool IsMoving
    {
        get
        {
            return _isMoving;
        }
        private set
        {
            _isMoving = value;
            animator.SetBool("isMoving", value);
        }
    }

    public bool MovingLeft
    {
        get
        {
            return _movingLeft;
        }
        private set
        {
            _movingLeft = value;
            animator.SetBool("movingLeft", value);
        }
    }

    public bool MovingRight
    {
        get
        {
            return _movingRight;
        }
        private set
        {
            _movingRight = value;
            animator.SetBool("movingRight", value);
        }
    }
    public bool IsJumping
    {
        get
        {
            return _isJumping;
        }
        private set
        {
            _isJumping = value;
            animator.SetBool("isJumping", value);
        }
    }
    public bool IsDashing
    {
        get
        {
            return _isDashing;
        }
        private set
        {
            _isDashing = value;
            animator.SetBool("isDashing", value);
        }
    }

    Rigidbody2D rb;
    Animator animator;

    public Grapple isAtt;
    private SpriteRenderer spriteRend;

    private void Awake()
    {
        transform = GetComponent<Transform>();
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        tr = GetComponent<TrailRenderer>();
        isAtt = GetComponent<Grapple>();
        touchingDirections = GetComponent<TouchingDirections>();
        spriteRend = GetComponent<SpriteRenderer>();
    }

    private void FixedUpdate()
    {
        if (IsDashing)
        {
            return;
        }
        else
        {
            rb.velocity = new Vector2(moveInput.x * walkSpeed, rb.velocity.y);
        }
        IsJumping = !touchingDirections.IsGrounded;
    }

    public void Move(InputAction.CallbackContext context)
    {
        moveInput = context.ReadValue<Vector2>();
        IsMoving = moveInput != Vector2.zero;
        if(IsMoving == true && moveInput.x > 0)
        {
            MovingRight = true;
            MovingLeft = false;
        }
        else if(IsMoving == true && moveInput.x < 0)
        {
            MovingLeft = true;
            MovingRight = false;
        }
        else if(IsMoving == false)
        {
            MovingLeft = false;
            MovingRight = false;
        }
    }

    public void Jump(InputAction.CallbackContext context) 
    {
        if (context.started && (touchingDirections.IsGrounded || jumpCount < 1))
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpImpulse);
            ///IsJumping = true;
            jumpCount++;
        }
        else if (touchingDirections.IsGrounded)
        {
            jumpCount = 0;
            ///IsJumping = false;
        }
        /*if (context.started && touchingDirections.IsGrounded)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpImpulse);
            if(touchingDirections.IsAirborne)
                IsJumping = true;
        }*/
    }

    public void Dash(InputAction.CallbackContext context)
    {
        if(context.started && canDash && rb.velocity.x != 0)
        {
            StartCoroutine(Dash());
            StartCoroutine(Invulnerability());
        }
    }

    private IEnumerator Dash()
    {
        /*if (touchingDirections.IsGrounded)
            transform.position.y = transform.position.x;
        ///new Vector3(transform.position.x, transform.position.y + 0.1f, transform.position.z);*/
        canDash = false;
        IsDashing = true;
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.velocity = new Vector2(rb.velocity.x * dashingPower, 0f);
        tr.emitting = true;
        yield return new WaitForSeconds(dashingTime);
        tr.emitting = false;
        rb.gravityScale = originalGravity;
        IsDashing = false;
        yield return new WaitForSeconds(dashingCooldown);
        canDash = true;

    }

    [SerializeField] private float iFramesDuration;
    [SerializeField] private int numberOfFlashes;
    

    private IEnumerator Invulnerability()
    {
        /*Debug.Log("Dash Invul");
        Physics2D.IgnoreLayerCollision(10, 11, true);
        for (int i = 0; i < numberOfFlashes; i++)
        {
            spriteRend.color = new Color(1, 0, 0, 0.5f);
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes));
            spriteRend.color = Color.white;
            yield return new WaitForSeconds(iFramesDuration / (numberOfFlashes));
        }
        Physics2D.IgnoreLayerCollision(10, 11, false);*/
        isInvincible = true;
        yield return new WaitForSeconds(dashingTime);
        isInvincible = false;
        yield return new WaitForSeconds(dashingCooldown);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (isInvincible)
        {
            // Ignore collisions while invincible
            Physics2D.IgnoreCollision(collision.collider, GetComponent<Collider2D>());
        }
    }
}
