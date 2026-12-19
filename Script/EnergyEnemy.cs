using UnityEngine;

public class EnergyEnemy : Enemy
{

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
        if (EnergyOrb != null)
        {
            int orbCount = 3;
            for (int i = 0; i < orbCount; i++)
            {
                Vector2 randomOffset = Random.insideUnitCircle * 0.5f;
                Vector3 spawnPos = transform.position + (Vector3)randomOffset;
                GameObject energy = Instantiate(EnergyOrb, spawnPos, Quaternion.identity);
                Destroy(energy, 10f);
            }
        }
        base.Die();
    }
}

