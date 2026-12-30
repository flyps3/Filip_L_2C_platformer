using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class playermovement : MonoBehaviour
{
    float HorizontalInput;
    float Movespeed = 5f;
    bool isFacingRight = false;
    float jumpPower = 6f;
    bool isJumping = false;
    private Animator anim;

    Rigidbody2D rb;
        
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        HorizontalInput = Input.GetAxis("Horizontal");


        FlipSprite();

        if (Input.GetButtonDown("Jump") && !isJumping)
        {
            rb.velocity = new Vector2(rb.velocity.x, jumpPower);
            isJumping = true;
        }

        anim.SetBool("Run", HorizontalInput != 0);
    }

    private void FixedUpdate()
    {
        rb.velocity = new Vector2(HorizontalInput * Movespeed, rb.velocity.y);
    }

    void FlipSprite()
    {
        if(isFacingRight && HorizontalInput < 0f || !isFacingRight && HorizontalInput > 0f)
        {
            isFacingRight = !isFacingRight;
            Vector3 ls = transform.localScale;
            ls.x *= -1f;
            transform.localScale = ls;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        isJumping = false;
    }
      
    private void Awake()
    {
        anim = GetComponent<Animator>();
    }
}
