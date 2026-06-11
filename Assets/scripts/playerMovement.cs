using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class playerMovement : MonoBehaviour
{
    public float speed = 5f;
    public bool canJump;
    public Animator playerAnimator;
    public Rigidbody2D rb2d;
    public int jumpForce;
    public SpriteRenderer spriteRenderer;

    // Am păstrat variabila pentru ca scriptul PlayerAttack sau logica de poziționare să nu dea erori în editor
    public Transform attackHitbox;

    private float horizontalInput = 0f;
    private float hitboxLocalXOffset;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        playerAnimator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (attackHitbox != null)
        {
            hitboxLocalXOffset = attackHitbox.localPosition.x;
            if (Mathf.Approximately(hitboxLocalXOffset, 0f))
            {
                hitboxLocalXOffset = 0.5f;
            }
        }
    }

    void Update()
    {
        // Verificăm dacă animatorul joacă în acest moment animația de atac
        if (playerAnimator != null)
        {
            AnimatorStateInfo stateInfo = playerAnimator.GetCurrentAnimatorStateInfo(0);

            // Dacă suntem în starea "attack_bandit", blocăm mișcarea și nu schimbăm animația
            if (stateInfo.IsName("attack_bandit"))
            {
                horizontalInput = 0f;
                return;
            }
        }

        // Citire taste: A (-1) sau D (1)
        horizontalInput = Input.GetAxisRaw("Horizontal");

        // Săritură
        if (Input.GetKeyDown(KeyCode.W) && canJump)
        {
            rb2d.AddForce(Vector2.up * jumpForce);
        }

        FlipAndAnimate();
    }


    void FixedUpdate()
    {
        // Mișcare fizică stabilă în Unity 2023
        rb2d.velocity = new Vector2(horizontalInput * speed, rb2d.velocity.y);
    }

    void FlipAndAnimate()
    {
        if (horizontalInput > 0f) // Merge la dreapta (Tasta D)
        {
            playerAnimator.Play("run-bandit");
            spriteRenderer.flipX = true;

            if (attackHitbox != null)
                attackHitbox.localPosition = new Vector3(-Mathf.Abs(hitboxLocalXOffset), attackHitbox.localPosition.y, attackHitbox.localPosition.z);
        }
        else if (horizontalInput < 0f) // Merge la stânga (Tasta A)
        {
            playerAnimator.Play("run-bandit");
            spriteRenderer.flipX = false;

            if (attackHitbox != null)
                attackHitbox.localPosition = new Vector3(Mathf.Abs(hitboxLocalXOffset), attackHitbox.localPosition.y, attackHitbox.localPosition.z);
        }
        else
        {
            playerAnimator.Play("idle-bandit");
        }
    }
}
