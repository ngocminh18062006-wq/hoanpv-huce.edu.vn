using TMPro.EditorUtilities;
using UnityEngine;

public class HealEnemy : Enemy
{
    [SerializeField] private float healValue = 100f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Player != null)
            {
                Player.TakeDamage(enemyDamage);
            }
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (Player != null)
            {
                Player.TakeDamage(stayDamage);
            }
        }
    }
    protected override void Die()
    {
        HealOtherEnemy();
        base.Die();
    }
    private void HealOtherEnemy()
    {
        Enemy[] enemies = FindObjectsByType<Enemy>();
        foreach(Enemy enemy in enemies)
        {
            if (enemy != this)
            {
                enemy.Heal(healValue);
            }
        }
    }
}
