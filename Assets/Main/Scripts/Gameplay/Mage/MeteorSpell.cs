using UnityEngine;

[CreateAssetMenu(menuName = "Spells/Meteor")]
public class MeteorSpell : SpellBase
{
    public float duration;

    public override void Cast(Vector3 position)
    {
        Debug.Log("Метеоритный дождь!");
    }
}