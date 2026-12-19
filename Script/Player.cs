using System;
using UnityEngine;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 0.5f;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private Animator animator;
    [SerializeField] private float maxHp = 100f;
    private float currentHp;
    [SerializeField] private Image ThanhHp;
    [SerializeField] private GameManager gameManager;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = gameObject.GetComponent<Animator>();
    }
    void Start()
    {
        currentHp = maxHp;
        UpdateHpBar();
    }


    void Update()
    {
        movePlayer();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            gameManager.PauseMenu();
        }
    }
    void movePlayer()
    {
        Vector2 playerInput = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        rb.linearVelocity = playerInput.normalized * moveSpeed;
        if (playerInput.x < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (playerInput.x > 0)
        {
            spriteRenderer.flipX = false;
        }
        if (playerInput != Vector2.zero)
        {
            animator.SetBool("IsRun",true);
        }
        else
        {
            animator.SetBool("IsRun", false);
        }
    }
    public void TakeDamage(float damage)
    {
        currentHp -= damage;
        currentHp = Mathf.Max(currentHp, 0);
        if (currentHp <= 0)
        {
            Die();
        }
        UpdateHpBar();
    }
    private void Die()
    {
        gameManager.GameOverMenu();
    }
    private void UpdateHpBar()
    {
        if (ThanhHp != null)
        {
            ThanhHp.fillAmount = currentHp / maxHp;
        }
    }
    public void Heal(float healAmount)
    {
        currentHp += healAmount;
        currentHp = Mathf.Min(currentHp, maxHp);
        UpdateHpBar();
    }
    public void AddMaxHp(float value)
    {
        maxHp += value;
        Heal(maxHp);
    }
    public void AddMoveSpeed(float value)
    {
        moveSpeed += value;
    }
}
