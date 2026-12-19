using System.Collections;
using UnityEngine;

public class BossEnemy : Enemy
{
    [SerializeField] private GameObject bulletPrefabs;
    [SerializeField] private Transform firePosition;
    [SerializeField] private float bulletSpeed = 10f;
    [SerializeField] private float roundBulletSpeed = 10f;
    [SerializeField] private GameObject miniEnemyPrefabs;
    [SerializeField] private float skillCooldown = 3f;
    [SerializeField] private GameObject usbPrefabs;
    private float nextSkillTime = 0f;
    protected override void Update()
    {
        base.Update();
        if(Time.time >= nextSkillTime)
        {
            UseSkill();
        }
    }
    protected override void Die()
    {
        Instantiate(usbPrefabs,transform.position,Quaternion.identity);
        base.Die();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player.TakeDamage(enemyDamage);
        }
    }
    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Player.TakeDamage(stayDamage);
        }
    }
    private IEnumerator SkillShot()
    {
        if (Player != null)
        {
            for (int i = 0; i < 3; i++)
            {
                Vector3 directionToPlayer = Player.transform.position - firePosition.position;
                directionToPlayer.Normalize();
                GameObject bullet = Instantiate(bulletPrefabs, firePosition.position, Quaternion.identity);
                EnemyBullet enemyBullet = bullet.AddComponent<EnemyBullet>();
                enemyBullet.SetMovementDirection(directionToPlayer * bulletSpeed);
                yield return new WaitForSeconds(0.05f);
            }
        }
    }
    private void SkillShotCircle()
    {
        const int bulletCount = 15;
        float angleStep = 360f / bulletCount;
        float randomStartAngle = Random.Range(0f, 360f);
        for(int i = 0;i < bulletCount; i++)
        {
            float angle = randomStartAngle + i * angleStep;
            Vector3 bulletDirection = new Vector3(Mathf.Cos(Mathf.Deg2Rad * angle), Mathf.Sin(Mathf.Deg2Rad * angle), 0);
            GameObject bullet = Instantiate(bulletPrefabs, transform.position, Quaternion.identity);
            EnemyBullet enemyBullet = bullet.AddComponent<EnemyBullet>();
            enemyBullet.SetMovementDirection(bulletDirection * roundBulletSpeed);
        }
    }
    private void SkillSummon()
    {
        int miniEnemy = 3;
        for (int i = 0; i < miniEnemy; i++)
        {
            Vector2 randomOffset = Random.insideUnitCircle * 1f;
            Vector3 spawnPos = transform.position + (Vector3)randomOffset;
            Instantiate(miniEnemyPrefabs, spawnPos, Quaternion.identity);
        }
    }
    private void SkillTeleport()
    {
        if (Player != null)
        {
            transform.position= Player.transform.position;
        }
    }
    private void RandomSkill()
    {
        int randomSkill = Random.Range(0, 4);
        switch (randomSkill)
        {
            case 0:
                StartCoroutine(SkillShot());
                break;
            case 1:
                SkillShotCircle();
                break;
            case 2:
                SkillSummon();
                break;
            case 3:
                SkillTeleport();
                break;
        }
    }
    private void UseSkill()
    {
        nextSkillTime = Time.time + skillCooldown;
        RandomSkill();
    }
}

