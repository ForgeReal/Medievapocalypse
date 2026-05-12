using UnityEngine;

public abstract class Building : MonoBehaviour, IDamageable
{
    [SerializeField] protected int maxHealth;
    [SerializeField] protected int currentHealth;
    [SerializeField] protected GameObject destroyedVersion;
    [SerializeField] protected GameObject destroyedEffectPrefab;

    protected virtual void Start()
    {
        currentHealth = maxHealth;

        BuildingManager.Instance.AddBuild(this);
    }

    public void TakeDamage(int MinDamage, int MaxDamage, int CritChance = 0, int CritMult = 1, Character attacker = null)
    {
        if (MinDamage < 0) MinDamage = 0;
        if (MaxDamage < MinDamage) MaxDamage = MinDamage;

        int randomDamage = Random.Range(MinDamage, MaxDamage + 1);
        int finalDamage = Random.Range(0, 100) < CritChance ? randomDamage * CritMult : randomDamage;

        currentHealth -= finalDamage;

        if (currentHealth <= 0)
        {
            BuildingDestroy();
        }
    }

    protected virtual void BuildingDestroy(bool destroyPlayer = false)
    {
        if (destroyedEffectPrefab != null)
        {
            GameObject destroyedEffect = Instantiate(destroyedEffectPrefab, transform.position, Quaternion.identity);
            ParticleSystem ps = destroyedEffect.GetComponent<ParticleSystem>();
            if (ps != null)
            {
                Destroy(destroyedEffect, ps.main.duration);
            }
            else
            {
                Destroy(destroyedEffect, 2f); 
            }
        }

        if (destroyedVersion != null)
        {
            Instantiate(destroyedVersion, transform.position, Quaternion.Euler(0f, Random.Range(0, 360), 0f));
            Instantiate(destroyedVersion, transform.position, Quaternion.Euler(0f, Random.Range(0, 360), 0f));
        }

        BuildingManager.Instance.RemoveBuild(this);
        Destroy(gameObject);
    }
}