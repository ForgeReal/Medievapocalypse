using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class BuildingPlacer : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField] private float maxRayDistance = 200f;

    [Header("Build Restrictions")]
    [SerializeField] private Transform buildCenter;
    [SerializeField] private float buildRadius;
    [SerializeField] private LayerMask buildingLayer;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 5000f;

    [Header("Visualization")]
    [SerializeField] private GameObject buildingFxPrefab;
    [SerializeField] private Color validBuildColor = new Color(0, 1, 0, 0.5f);
    [SerializeField] private Color invalidBuildColor = new Color(1, 0, 0, 0.5f);
    [SerializeField] private TextMeshProUGUI limitMageInfo;
    [SerializeField] private TextMeshProUGUI limitBuildingsInfo;
    [SerializeField] private TextMeshProUGUI notCoinsInfo;

    // Настройки дыхания текста
    private Tween tween;
    public Tween Tween => tween;
    private TextMeshProUGUI lastInfoPanel;
    private float minAlpha = 0.3f;
    private float maxAlpha = 1f;
    private float totalDuration = 3f;
    private int breaths = 2;
    private Ease fadeOutEase = Ease.InQuad;
    private Ease fadeInEase = Ease.OutQuad;

    private InteractBuildings buildingsScript;
    private GameObject previewBuilding;
    private float currentRotationY = 0f;
    private Material previewMaterial;
    private bool currentPlacementValid = false;

    private GameObject buildingPrefab;

    public bool IsPlacing { get; private set; }

    private void SetupPreviewMaterial()
    {
        Renderer renderer = previewBuilding.GetComponent<Renderer>();
        if (renderer != null)
        {
            previewMaterial = new Material(renderer.material);
            renderer.material = previewMaterial;
        }
    }

    private void LateUpdate()
    {
        if (!IsPlacing || previewBuilding == null)
            return;

        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());

        if (Physics.Raycast(ray, out RaycastHit hit, maxRayDistance, groundLayer))
        {
            Vector3 pos = hit.point;
            previewBuilding.transform.position = pos;

            // Вращение колесиком мыши
            float scroll = Mouse.current.scroll.ReadValue().y;
            if (Mathf.Abs(scroll) > 0.01f)
            {
                currentRotationY += scroll * rotationSpeed * Time.deltaTime;
            }

            previewBuilding.transform.rotation = Quaternion.Euler(0f, currentRotationY, 0f);

            currentPlacementValid = CanBuildAtPosition(pos);
            UpdatePreviewVisual(currentPlacementValid);

            if (Mouse.current.leftButton.wasPressedThisFrame && currentPlacementValid)
            {
                PlaceBuilding();
            }
        }
    }

    private bool CanBuildAtPosition(Vector3 position)
    {
        if (!IsWithinBuildRadius(position))
            return false;

        if (HasCollision(position))
            return false;

        return true;
    }

    private bool IsWithinBuildRadius(Vector3 position)
    {
        if (buildCenter == null)
            return true;

        float distance = Vector3.Distance(position, buildCenter.position);
        return distance <= buildRadius;
    }

    private bool HasCollision(Vector3 position)
    {
        Collider buildingCollider = previewBuilding.GetComponent<Collider>();
        if (buildingCollider == null)
            return false;

        Vector3 originalPosition = previewBuilding.transform.position;
        previewBuilding.transform.position = position;

        Collider[] hitColliders = Physics.OverlapBox(
            position,
            buildingCollider.bounds.extents,
            previewBuilding.transform.rotation,
            buildingLayer
        );

        previewBuilding.transform.position = originalPosition;

        foreach (Collider col in hitColliders)
        {
            if (col.gameObject != previewBuilding)
            {
                return true;
            }
        }

        return false;
    }

    private void UpdatePreviewVisual(bool isValid)
    {
        if (previewMaterial == null)
            SetupPreviewMaterial();

        if (previewMaterial != null)
        {
            Color newColor = isValid ? validBuildColor : invalidBuildColor;
            previewMaterial.color = newColor;
        }
    }

    public void StartBuilding(GameObject prefab)
    {
        if (IsPlacing)
            return;

        if (prefab == null)
            return;

        InteractBuildings building = prefab.GetComponent<InteractBuildings>();

        if (prefab.GetComponent<MageTowerBuilding>() != null && MageTowerManager.IsBuilt)
        {
            InfoPanelActive(limitMageInfo);
            return;
        }

        if (BuildingManager.Instance.CheckBuildingCountIsMax())
        {
            InfoPanelActive(limitBuildingsInfo);
            return;
        }

        currentRotationY = 0f;

        buildingPrefab = prefab;
        buildingsScript = building;

        if (BalanceManager.Instance.CurrentBalance < buildingsScript.ConstructionPrice)
        {
            InfoPanelActive(notCoinsInfo);
            return;
        }

        previewBuilding = Instantiate(buildingPrefab);

        InteractBuildings previewScript = previewBuilding.GetComponent<InteractBuildings>();
        if (previewScript != null)
            previewScript.enabled = false;

        SetupPreviewMaterial();
        IsPlacing = true;
    }

    private void PlaceBuilding()
    {
        IsPlacing = false;

        // Снимаем деньги
        BalanceManager.Instance.MinusBalance(buildingsScript.ConstructionPrice);

        GameObject buildingFx = Instantiate(buildingFxPrefab, previewBuilding.transform.position, previewBuilding.transform.rotation);
        Instantiate(buildingPrefab, previewBuilding.transform.position, previewBuilding.transform.rotation);

        Destroy(buildingFx, buildingFx.GetComponent<ParticleSystem>().main.duration);

        // Удаляем превью
        if (previewMaterial != null)
            Destroy(previewMaterial);

        Destroy(previewBuilding);
        previewBuilding = null;
    }

    // Отмена строительства 
    public void CancelBuilding()
    {
        if (!IsPlacing)
            return;

        IsPlacing = false;

        if (previewMaterial != null)
            Destroy(previewMaterial);

        if (previewBuilding != null)
            Destroy(previewBuilding);

        previewBuilding = null;
    }

    private void Update()
    {
        // Отмена строительства по ПКМ
        if (IsPlacing && Mouse.current.rightButton.wasPressedThisFrame)
        {
            CancelBuilding();
        }
    }

    private void InfoPanelActive(TextMeshProUGUI infoPanel)
    {
        if (tween != null && tween.IsActive())
        {
            tween.Kill();
        }

        infoPanel.DOKill();

        if (lastInfoPanel != null)
            lastInfoPanel.gameObject.SetActive(false);

        infoPanel.gameObject.SetActive(true);
        lastInfoPanel = infoPanel;

        Color color = infoPanel.color;
        color.a = maxAlpha;
        infoPanel.color = color;

        float singleBreathDuration = totalDuration / breaths;

        tween = DOTween.Sequence()
            .Append(infoPanel.DOFade(minAlpha, singleBreathDuration / 2f).SetEase(fadeOutEase))
            .Append(infoPanel.DOFade(maxAlpha, singleBreathDuration / 2f).SetEase(fadeInEase))
            .SetLoops(breaths, LoopType.Restart)
            .OnComplete(() =>
            {
                infoPanel.gameObject.SetActive(false);
            });
    }

    private void OnDestroy()
    {
        tween?.Kill();
    }
}