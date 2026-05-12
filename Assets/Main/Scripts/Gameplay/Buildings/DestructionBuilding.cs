using UnityEngine;
using UnityEngine.InputSystem;

public class DestructionBuilding : MonoBehaviour
{
    [SerializeField] private GameObject destroyPanel;
    [SerializeField] private LayerMask buildingLayer;
    [SerializeField] private BuildingPlacer buildingPlacer;

    private InteractBuildings building;

    private void Update()
    {
        if (Mouse.current.rightButton.wasPressedThisFrame && !buildingPlacer.IsPlacing)
        {
            Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

            if (Physics.Raycast(ray, out RaycastHit hit, 200, buildingLayer))
            {
                building = hit.collider.GetComponent<InteractBuildings>();

                if (building != null)
                {
                    if (destroyPanel != null)
                    {
                        destroyPanel.SetActive(true);
                    }
                }
            }
        }
    }

    public void Destruction()
    {
        if (building != null)
        {
            building.CallDestroy();
            destroyPanel.SetActive(false);
        }
    }

    public void CancelDestruction()
    {
        if (building != null)
        {
            destroyPanel.SetActive(false);
        }
    }
}