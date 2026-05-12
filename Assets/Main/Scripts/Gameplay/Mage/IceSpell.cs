using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Ice")]
public class IceSpell : SpellBase
{
    public float stanDuration;

    public override void Cast(Vector3 position)
    {
        Debug.Log("Ледяной удар!");
    }
}