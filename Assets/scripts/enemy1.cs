using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class enemy1 : MonoBehaviour
{
    public Rigidbody2D rb;
    public Transform pointA;
    public Transform pointB;
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    [Header("Setări Mișcare")]
    public float speed = 3f;
    private Vector3 target;
    public bool movingToB;

    [Header("Setări Atac")]
    public float attackCooldown = 1.5f; // Timpul în secunde dintre atacuri
    public int attackDamage = 10;       // Cât damage să îi dea jucătorului
    private bool isAttacking = false;
    private bool playerIsTouching = false;
    private float nextAttackTime = 0f;
    private GameObject collidingPlayer; // Salvăm referința jucătorului atins pentru damage

    [Header("Setări Orientare Sprite")]
    [Tooltip("Bifează sau debifează această căsuță în Inspector dacă inamicul merge cu spatele!")]
    public bool inverseazăFațaSpriteului = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Desprindem punctele de inamic la pornire pentru a rămâne fixe în spațiu
        if (pointA != null) pointA.parent = null;
        if (pointB != null) pointB.parent = null;

        target = pointB.position;
        movingToB = true;

        if (animator != null)
        {
            animator.Play("enemy_walk");
        }
    }

    void Update()
    {
        // Dacă jucătorul este lipit de inamic ȘI a trecut timpul de cooldown, declanșăm atacul
        if (playerIsTouching && Time.time >= nextAttackTime && !isAttacking)
        {
            StartCoroutine(AttackRoutine());
            return;
        }

        if (isAttacking) return;

        // --- Logica de Patrulare ---
        float distanceToTarget = Mathf.Abs(transform.position.x - target.x);

        if (distanceToTarget < 0.2f)
        {
            if (movingToB)
            {
                target = pointA.position;
                movingToB = false;
            }
            else
            {
                target = pointB.position;
                movingToB = true;
            }
        }

        AjusteazăDirecțiaVizuală();
    }

    void FixedUpdate()
    {
        // Oprim inamicul pe loc dacă atacă sau dacă este lipit de jucător ca să nu îl împingă
        if (isAttacking || playerIsTouching)
        {
            rb.velocity = new Vector2(0f, rb.velocity.y);
            return;
        }

        float direction = (target.x - transform.position.x) > 0 ? 1f : -1f;
        rb.velocity = new Vector2(direction * speed, rb.velocity.y);
    }

    // Se declanșează când jucătorul îl atinge pe inamic
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerIsTouching = true;
            collidingPlayer = collision.gameObject;
        }
    }

    // Se declanșează când jucătorul se îndepărtează de inamic
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            playerIsTouching = false;
            collidingPlayer = null;
        }
    }

    IEnumerator AttackRoutine()
    {
        isAttacking = true;
        nextAttackTime = Time.time + attackCooldown;

        // Întoarcem inamicul cu fața spre jucător înainte de lovitură
        AjusteazăFațaCătreJucător();

        if (animator != null)
        {
            animator.Play("enemy_attack");
        }

        // --- LOGICA DE DAMAGE CĂTRE SCRIPTUL LIFEBAR ---
        if (collidingPlayer != null)
        {
            // Căutăm scriptul bării de viață pe jucător
            lifebar playerLifebar = collidingPlayer.GetComponent<lifebar>();

            if (playerLifebar == null)
            {
                playerLifebar = FindFirstObjectByType<lifebar>();
            }

            if (playerLifebar != null)
            {
                // REPARAT: Apelăm funcția proaspăt creată din lifebar.cs
                playerLifebar.TakeDamage();

                Debug.Log("Inamicul a rulat cu succes funcția TakeDamage pe jucător!");
            }
        }


        // Așteptăm să se termine fizic mișcarea sabiei (0.5 secunde)
        yield return new WaitForSeconds(0.5f);

        isAttacking = false;

        if (animator != null)
        {
            animator.Play("enemy_walk");
        }
    }

    void AjusteazăDirecțiaVizuală()
    {
        if (spriteRenderer == null || rb == null) return;

        // REPARAT: Logica de întoarcere pe baza vitezei fizice reale
        if (rb.velocity.x > 0.1f) // Se mișcă spre DREAPTA
        {
            spriteRenderer.flipX = inverseazăFațaSpriteului ? false : true;
        }
        else if (rb.velocity.x < -0.1f) // Se mișcă spre STÂNGA
        {
            spriteRenderer.flipX = inverseazăFațaSpriteului ? true : false;
        }
    }

    void AjusteazăFațaCătreJucător()
    {
        if (spriteRenderer == null || collidingPlayer == null) return;

        if (collidingPlayer.transform.position.x > transform.position.x) // Jucătorul e în dreapta
        {
            spriteRenderer.flipX = inverseazăFațaSpriteului ? false : true;
        }
        else // Jucătorul e în stânga
        {
            spriteRenderer.flipX = inverseazăFațaSpriteului ? true : false;
        }
    }
}
