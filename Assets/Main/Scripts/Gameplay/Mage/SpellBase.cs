using UnityEngine;

public abstract class SpellBase : ScriptableObject
{
    public string spellName;
    public float cooldown; 
    public float radius;

    public bool IsReady()
    {
        return SpellRunner.Instance.IsReady();
    }

    public void TriggerCooldown()
    {
        SpellRunner.Instance.StartGlobalCooldown(cooldown);
    }

    public abstract void Cast(Vector3 position);
}