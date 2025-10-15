using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class TouchingDirections : MonoBehaviour
{
    public ContactFilter2D castFilter;
    BoxCollider2D touchingCol;
    Rigidbody2D rb;
    RaycastHit2D[] groundHits = new RaycastHit2D[5];
    public float groundDistance = 0.05f;
    Animator animator;

    [SerializeField] private bool _isGrounded;
    [SerializeField] private bool _isAirborne;

    public bool IsGrounded
    {
        get
        {
            return _isGrounded;
        }
        private set
        {
            _isGrounded = value;
            animator.SetBool("isGrounded", value);
        }
    }

    public bool IsAirborne
    {
        get
        {
            return _isAirborne;
        }
        private set
        {
            _isAirborne = value;
        }
    }

    private void Awake()
    {
        touchingCol = GetComponent<BoxCollider2D>();
        animator  = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        IsGrounded = touchingCol.Cast(Vector2.down, castFilter, groundHits, groundDistance) > 0;
        IsAirborne = !IsGrounded;
    }

}
