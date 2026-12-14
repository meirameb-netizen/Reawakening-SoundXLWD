using UnityEngine;

public class EnemyAttack : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public GameObject eyes;

    [Header("Attack Settings")]
    public float attackDamage = 10f;
    public float attackRange = 2.1f;
    public float attackCooldown = 1.5f;

    private float nextAttackTime;

    void Update()
    {
        if (playerHealth == null)
            return;

        // Dormant enemies cannot attack
        if (eyes == null || !eyes.activeInHierarchy)
            return;

        float distance = Vector3.Distance(
            transform.position,
            playerHealth.transform.position);

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + attackCooldown;

            playerHealth.TakeDamage(attackDamage);
        }
    }
}