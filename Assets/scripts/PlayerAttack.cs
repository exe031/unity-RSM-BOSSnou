using UnityEngine;
using System.Collections;

public class PlayerAttack : MonoBehaviour
{
    public float attackDamage = 25f;
    public float attackCooldown = 0.6f;
    public float damageDelay = 0.2f;
    public KeyCode attackKey = KeyCode.Z;
    public float attackRange = 1.5f;

    private Animator _anim;
    private float _attackTimer;
    private bool _isAttacking;

    private static readonly int HashAttack = Animator.StringToHash("isAttack");

    private void Awake()
    {
        _attackTimer = attackCooldown;

        // Căutăm Animator-ul pe obiectul curent
        _anim = GetComponent<Animator>();

        // Dacă nu îl găsește (pentru că scriptul e pus pe un obiect copil), îl caută pe obiectul părinte
        if (_anim == null)
        {
            _anim = GetComponentInParent<Animator>();
        }

        // Verificare de siguranță în consolă
        if (_anim == null)
        {
            Debug.LogError("⚠️ [PlayerAttack] NU a fost găsit nicio componentă Animator pe acest obiect și nici pe părinții lui!");
        }
    }

    private void Update()
    {
        _attackTimer -= Time.deltaTime;

        if (Input.GetKeyDown(attackKey) && _attackTimer <= 0f && !_isAttacking)
        {
            StartCoroutine(AttackRoutine());
        }
    }

    private IEnumerator AttackRoutine()
    {
        _isAttacking = true;
        _attackTimer = attackCooldown;

        if (_anim != null)
        {
            _anim.SetTrigger(HashAttack);
        }

        yield return new WaitForSeconds(damageDelay);

        // Crează un cerc invizibil în jurul poziției pentru a detecta coliziunile
        Vector3 attackCenter = (_anim != null) ? _anim.transform.position : transform.position;
        Collider2D[] hits = Physics2D.OverlapCircleAll(attackCenter, attackRange);

        // Trecem prin toate obiectele lovite din cerc
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                // Căutăm scriptul de viață al inamicului
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    enemy.TakeDamage((int)attackDamage);
                }
            }
        }

        yield return new WaitForSeconds(attackCooldown - damageDelay);
        _isAttacking = false;
    }

    private void OnDrawGizmosSelected()
    {
        // Desenează cercul albastru în Scene View ca să vezi raza atacului direct în editor
        Gizmos.color = Color.blue;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}