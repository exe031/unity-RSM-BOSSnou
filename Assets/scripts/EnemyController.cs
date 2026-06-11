using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float moveSpeed = 2f;
    public float detectionRange = 5f;
    public float meleeDamage = 1f;
    public float meleeCooldown = 1f;
    public int health = 100;

    private Animator _anim;
    private Rigidbody2D _rb;
    private Transform _playerTransform;
    private lifebar _playerLifebar;
    private bool _playerInAttackRange;
    private float _meleeTimer;
    private bool _isDead;

    private static readonly int HashRunning = Animator.StringToHash("isRunning");
    private static readonly int HashMelee   = Animator.StringToHash("isMelee");
    private static readonly int HashDead    = Animator.StringToHash("isDead");

    private void Awake()
    {
        _anim = GetComponent<Animator>();
        _rb = GetComponent<Rigidbody2D>();

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            _playerTransform = player.transform;
            _playerLifebar = player.GetComponent<lifebar>();
        }
    }

    private void Update()
    {
        if (_isDead || _playerTransform == null) return;

        float dist = Vector2.Distance(transform.position, _playerTransform.position);
        _meleeTimer -= Time.deltaTime;

        if (_playerInAttackRange && _meleeTimer <= 0f)
        {
            DoMeleeAttack();
        }
        else if (dist <= detectionRange && !_playerInAttackRange)
        {
            Chase();
        }
        else if (dist > detectionRange)
        {
            Idle();
        }

        FacePlayer();
    }

    private void Chase()
    {
        Vector2 dir = ((Vector2)_playerTransform.position - (Vector2)transform.position).normalized;
        _rb.velocity = new Vector2(dir.x * moveSpeed, _rb.velocity.y);
        _anim.SetBool(HashRunning, true);
    }

    private void Idle()
    {
        _rb.velocity = new Vector2(0f, _rb.velocity.y);
        _anim.SetBool(HashRunning, false);
    }

    private void DoMeleeAttack()
    {
        _rb.velocity = new Vector2(0f, _rb.velocity.y);
        _anim.SetBool(HashRunning, false);
        _anim.SetTrigger(HashMelee);
        _meleeTimer = meleeCooldown;

        if (_playerLifebar != null)
        {
            _playerLifebar.playerLife -= (int)meleeDamage;
            _playerLifebar.healthBar.SetHealth(_playerLifebar.playerLife);
        }
    }

    private void FacePlayer()
    {
        if (_playerTransform == null) return;
        float dirX = _playerTransform.position.x - transform.position.x;
        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * (dirX < 0 ? 1f : -1f);
        transform.localScale = s;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
            _playerInAttackRange = true;
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            _playerInAttackRange = false;
            _anim.SetBool(HashRunning, true);
        }
    }

    public void TakeDamage(int damage)
    {
        if (_isDead) return;
        health -= damage;
        Debug.Log(gameObject.name + " took " + damage + " damage. HP: " + health);
        if (health <= 0)
            Die();
    }

    private void Die()
    {
        _isDead = true;
        _rb.velocity = Vector2.zero;
        _anim.SetBool(HashRunning, false);
        _anim.SetBool(HashDead, true);
        Collider2D col = GetComponent<Collider2D>();
        if (col != null) col.enabled = false;
        Destroy(gameObject, 2f);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
    }
}