using System.Collections;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 30;
    private int currentHealth;

    public Animator animator;
    private bool isDead = false;
    private bool isRecoveringFromHit = false; // Ne asigură că inamicul nu se blochează în Hit

    void Start()
    {
        currentHealth = maxHealth;
        animator = GetComponent<Animator>();
    }

    // Această funcție este apelată de jucător când lovește inamicul
    public void TakeDamage(int damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        Debug.Log(gameObject.name + " a primit " + damage + " daune. Viață rămasă: " + currentHealth);

        // LOGICĂ CURĂȚATĂ: Am șters complet codul care modifica Sprite Mask-ul de viață

        if (currentHealth <= 0)
        {
            StartCoroutine(DieRoutine());
        }
        else
        {
            // Pornim corutina de Hit pentru a preveni blocarea în animație
            if (!isRecoveringFromHit)
            {
                StartCoroutine(HitRoutine());
            }
        }
    }

    // Corutină care rezolvă blocarea inamicului în starea de Hit
    IEnumerator HitRoutine()
    {
        isRecoveringFromHit = true;

        // Dezactivăm temporar patrularea ca să nu tremure spritul în timpul loviturii
        enemy1 patrolScript = GetComponent<enemy1>();
        if (patrolScript != null) patrolScript.enabled = false;

        if (animator != null)
        {
            animator.Play("enemy_hit");
        }

        // Așteaptă lungimea fizică a animației tale de hit (aprox. 0.3 secunde)
        yield return new WaitForSeconds(0.3f);

        // Dacă nu a murit între timp, îl trimitem înapoi în starea de mers
        if (!isDead)
        {
            if (patrolScript != null) patrolScript.enabled = true;
            if (animator != null) animator.Play("enemy_walk");
        }

        isRecoveringFromHit = false;
    }

    // Lasă animația de moarte să se joace complet înainte ca fizica să înghețe corpul pe sol
    IEnumerator DieRoutine()
    {
        isDead = true;
        Debug.Log(gameObject.name + " a murit!");

        // Oprim patrularea
        enemy1 patrolScript = GetComponent<enemy1>();
        if (patrolScript != null) patrolScript.enabled = false;

        // Oprim doar viteza inițială, lăsăm animația să ruleze pe loc
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }

        // Rulăm animația de moarte (enemy_dead)
        if (animator != null)
        {
            animator.Play("enemy_dead");
        }

        // AȘTEPTARE: Lăsăm animația de moarte să se desfășoare complet (aprox. 0.6 secunde)
        yield return new WaitForSeconds(0.6f);

        // Înghețăm corpul definitiv pe pământ ca o statuie
        if (rb != null)
        {
            rb.bodyType = RigidbodyType2D.Kinematic;
            rb.constraints = RigidbodyConstraints2D.FreezeAll;
        }

        Collider2D collider = GetComponent<Collider2D>();
        if (collider != null)
        {
            collider.isTrigger = true;
        }

        // Ștergem corpul de pe hartă după încă 3 secunde pentru performanță
        Destroy(gameObject, 3f);
    }
}