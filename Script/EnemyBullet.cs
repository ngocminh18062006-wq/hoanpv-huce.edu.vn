using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    private Vector3 bulletDirection;
    void Start()
    {
        Destroy(gameObject, 5f);
    }

    void Update()
    {
        if(bulletDirection == Vector3.zero)
        {
            return;
        }
        transform.position += bulletDirection * Time.deltaTime;
    }
    public void SetMovementDirection(Vector3 direction)
    {
        bulletDirection = direction;
    }
    public void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }
    }
}
