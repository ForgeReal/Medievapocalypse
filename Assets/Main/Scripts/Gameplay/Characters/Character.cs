using UnityEngine;
using UnityEngine.AI;

public abstract class Character : MonoBehaviour, IDamageable
{
    [Header("Main stats")]
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int currentHealth;
    [SerializeField] protected int minDamage;
    [SerializeField] protected int maxDamage;
    [SerializeField, Range(0, 100)] protected int critChance;
    [SerializeField, Range(1, 5)] protected int critMult;
    [SerializeField] protected float moveSpeed;
    [SerializeField] protected float attackRange;
    [SerializeField] protected float attackCooldown;

    [Header("Components")]
    protected CapsuleCollider characterCollider;
    protected Animator animator;
    protected NavMeshAgent agent;

    [Header("States")]
    [SerializeField] protected bool isDead = false;

    protected virtual void Awake()
    {
        characterCollider = GetComponent<CapsuleCollider>();
        animator = GetComponentInChildren<Animator>(); 
        agent = GetComponent<NavMeshAgent>();
    }

    protected virtual void Start()
    {
        currentHealth = maxHealth;

        agent.speed = moveSpeed;
    }

    public virtual void TakeDamage(int MinDamage, int MaxDamage, int CritChance, int CritMult, Character attacker = null)
    {
        if (MinDamage < 0) MinDamage = 0;
        if (MaxDamage < MinDamage) MaxDamage = MinDamage;

        int randomDamage = Random.Range(MinDamage, MaxDamage + 1);
        int finalDamage = Random.Range(0, 100) < CritChance ? randomDamage * CritMult : randomDamage;

        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        isDead = true;
        currentHealth = 0;

        if (animator != null)
            animator.SetTrigger("Die");

        if (agent != null)
            agent.isStopped = true;

        if (characterCollider != null)
            characterCollider.enabled = false;
    }
}