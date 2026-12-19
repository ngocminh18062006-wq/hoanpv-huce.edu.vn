using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public abstract class Enemy : MonoBehaviour
{
    [SerializeField] protected float enemyMoveSpeed = 5f;
    protected Player Player;
    [SerializeField] protected float maxHp = 100f;
    protected float currentHp;
    [SerializeField] private Image ThanhHp;
    [SerializeField] protected float enemyDamage = 10f;
    [SerializeField] protected float stayDamage = 0.1f;
    [SerializeField] protected GameObject EnergyOrb;
    [SerializeField] protected float healPlayer = 5f;
    protected virtual void Start()
    {
        Player = FindAnyObjectByType<Player>();
        currentHp = maxHp;
        UpdateHpBar();
    }
    protected virtual void Update()
    {
        moveToPlayer();
    }
    protected void moveToPlayer()
    {
        if (Player != null)
        {
            transform.position = Vector2.MoveTowards(transform.position, Player.transform.position, enemyMoveSpeed*Time.deltaTime);
        }
        flipEnemy();
    }
    protected void flipEnemy()
    {
        if(Player != null)
        {
            transform.localScale = new Vector3(Player.transform.position.x < transform.position.x ? -1 : 1, 1, 1);
        }
    }
    public virtual void TakeDamage(float damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        UpdateHpBar();
        if (currentHp <= 0)
        {
            Die();
        }
    }
    protected virtual void Die()
    {
        if (Player != null)
        {
            Player.Heal(healPlayer);
        }
        if (EnergyOrb != null)
        {
            GameObject energy = Instantiate(EnergyOrb, transform.position, Quaternion.identity);
            Destroy(energy, 10f);
        }
        GameManager.Instance.EnemyKilled();
        Destroy(gameObject);
    }
    protected void UpdateHpBar()
    {
            if(ThanhHp!= null)
        {
            ThanhHp.fillAmount = currentHp / maxHp;
        }
    }
    public void Heal(float HealValue)
    {
        if(currentHp < maxHp)
        {
            currentHp += HealValue;
            currentHp = Mathf.Min(currentHp, maxHp);
            UpdateHpBar();
        }
    }
}