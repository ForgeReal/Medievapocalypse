using UnityEngine;

public class SpellRunner : MonoBehaviour
{
    public static SpellRunner Instance;

    private float globalCooldownTimer = 0f;
    private bool isOnCooldown = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Update()
    {
        if (isOnCooldown)
        {
            globalCooldownTimer -= Time.deltaTime;

            if (globalCooldownTimer <= 0f)
            {
                isOnCooldown = false;
                globalCooldownTimer = 0f;
            }
        }
    }

    public bool IsReady()
    {
        return !isOnCooldown;
    }

    public void StartGlobalCooldown(float cooldown)
    {
        if (!isOnCooldown)
        {
            isOnCooldown = true;
            globalCooldownTimer = cooldown;
        }
    }

    public float GetRemainingCooldown()
    {
        return globalCooldownTimer;
    }
}