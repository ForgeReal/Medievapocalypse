public interface IDamageable
{
    void TakeDamage(int MinDamage, int MaxDamage, int CritChance = 0, int CritMult = 1, Character attacker = null);
}