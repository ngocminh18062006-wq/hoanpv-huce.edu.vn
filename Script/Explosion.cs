using UnityEngine;

public class Explosion : MonoBehaviour
{
    [SerializeField] private float Damage = 20f;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.GetComponent<Player>();
        if (collision.CompareTag("Player"))
        {
            player.TakeDamage(Damage);
        }
    }
    public void DestroyExplosion()
    {
        Destroy(gameObject);
    }
}
