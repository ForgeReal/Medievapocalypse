using UnityEngine;
using System.Collections;

[CreateAssetMenu(menuName = "Spells/EnergyStrike")]
public class EnergyStrikeSpell : SpellBase
{
    public float delay;

    public override void Cast(Vector3 position)
    {
        Debug.Log("Зарядка...");
        SpellRunner.Instance.StartCoroutine(DelayedCast());
    }

    private IEnumerator DelayedCast()
    {
        yield return new WaitForSeconds(delay);
        Debug.Log("БАХ!");
    }
}