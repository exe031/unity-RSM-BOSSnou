using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    public float damage = 1f;

    private void OnTriggerEnter2D(Collider2D other)
    {
        EnemyController enemy = other.GetComponent<EnemyController>();
        if (enemy != null)
            enemy.TakeDamage((int)damage);
    }
}