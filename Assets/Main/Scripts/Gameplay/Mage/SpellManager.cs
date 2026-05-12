using UnityEngine;
using UnityEngine.InputSystem;

public class SpellManager : MonoBehaviour
{
    public static SpellManager Instance;

    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private GameObject previewPrefab;

    private SpellBase currentSpell;
    private bool isTargeting;

    private GameObject currentPreview;
    private Vector3 currentHitPoint;

    private void Awake()
    {
        Instance = this;
    }

    public void SelectSpell(SpellBase spell)
    {
        if (!spell.IsReady())
        {
            return;
        }

        currentSpell = spell;
        isTargeting = true;

        // создаём превью
        if (currentPreview != null)
            Destroy(currentPreview);

        currentPreview = Instantiate(previewPrefab);
    }

    private void Update()
    {
        if (!isTargeting || currentPreview == null) return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, 200f, groundLayer))
        {
            currentHitPoint = hit.point;

            currentPreview.transform.position = currentHitPoint;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            CastSpell();
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelSpell();
        }
    }

    private void CastSpell()
    {
        currentSpell.Cast(currentHitPoint);
        currentSpell.TriggerCooldown();

        isTargeting = false;

        if (currentPreview != null)
            Destroy(currentPreview);
    }

    private void CancelSpell()
    {
        isTargeting = false;

        if (currentPreview != null)
            Destroy(currentPreview);
    }
}