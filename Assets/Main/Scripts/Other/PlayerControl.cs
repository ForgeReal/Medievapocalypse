using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerControl : MonoBehaviour
{
    [Header("Componets")]
    [SerializeField] private Transform cameraTarget;
    [SerializeField] private CinemachineOrbitalFollow orbitalFollow;
    [SerializeField] private BuildingPlacer buildingPlacer;

    [Header("Movement settings")]
    [SerializeField] AnimationCurve moveSpeedZoomCurve = AnimationCurve.Linear(0f, 0.3f, 1f, 1f);
    [SerializeField] private float moveSpeed;               //Вынести в настройки
    [SerializeField] private float acceleration;
    [SerializeField] private float deceleration;
    Vector3 velocity = Vector3.zero;

    [Header("Orbit settings")]
    [SerializeField] private float orbitalSens;             //Вынести в настройки
    [SerializeField] private float orbitalSmoothing;

    [Header("Zoom settings")]
    [SerializeField] private float zoomSpeed;               //Вынести в настройки
    [SerializeField] private float zoomSmoothing;
    private float currentZoomSpeed = 0f;

    public float ZoomLevel
    {
        get
        {
            InputAxis axis = orbitalFollow.RadialAxis;
            return Mathf.InverseLerp(axis.Range.x, axis.Range.y, axis.Value);
        }
    }

    #region InputControls

    private Vector2 moveInput;
    private Vector2 lookInput;
    private Vector2 scrollInput;

    private bool middleClickInput = false;

    private void OnMove(InputValue value)
    {
        moveInput = value.Get<Vector2>();
    }

    private void OnLook(InputValue value)
    {
        lookInput = value.Get<Vector2>();
    }

    private void OnScrollWheel(InputValue value)
    {
        scrollInput = value.Get<Vector2>();
    }

    private void OnMiddleClick(InputValue value)
    {
        middleClickInput = value.isPressed;
    }

    #endregion

    private void LateUpdate()
    {
        float deltaTime = Time.deltaTime;

        UpdateMovement(deltaTime);
        UpdateOrbit(deltaTime);
        UpdateZoom(deltaTime);
    }

    private void UpdateMovement(float deltaTime)
    {
        Vector3 forward = Camera.main.transform.forward;
        forward.y = 0f;
        forward.Normalize();

        Vector3 right = Camera.main.transform.right;
        right.y = 0f;
        right.Normalize();

        float zoomMult = moveSpeedZoomCurve.Evaluate(ZoomLevel);

        Vector3 inputDir = new Vector3(moveInput.x, 0, moveInput.y);

        inputDir = Vector3.ClampMagnitude(inputDir, 1f);

        Vector3 pos = cameraTarget.position;

        Vector3 targetVelocity = inputDir * moveSpeed * zoomMult;

        if (inputDir.sqrMagnitude > 0.01f)
        {
            velocity = Vector3.MoveTowards(velocity, targetVelocity, acceleration * deltaTime);
        }
        else
        {
            velocity = Vector3.MoveTowards(velocity, Vector3.zero, deceleration * deltaTime);
        }

        Vector3 motion = velocity * deltaTime;

        cameraTarget.position += forward * motion.z + right * motion.x;

        pos = cameraTarget.position;

        cameraTarget.position = pos;
    }

    private void UpdateOrbit(float deltaTime)
    {
        Vector2 orbitInput = lookInput * (middleClickInput ? 1f : 0f);
        orbitInput *= orbitalSens;

        InputAxis horizontalAxis = orbitalFollow.HorizontalAxis;
        InputAxis verticalAxis = orbitalFollow.VerticalAxis;

        horizontalAxis.Value = Mathf.Lerp(horizontalAxis.Value, horizontalAxis.Value + orbitInput.x, orbitalSmoothing * deltaTime);
        verticalAxis.Value = Mathf.Lerp(verticalAxis.Value, verticalAxis.Value - orbitInput.y, orbitalSmoothing * deltaTime);

        verticalAxis.Value = Mathf.Clamp(verticalAxis.Value, verticalAxis.Range.x, verticalAxis.Range.y);

        orbitalFollow.HorizontalAxis = horizontalAxis;
        orbitalFollow.VerticalAxis = verticalAxis;
    }

    private void UpdateZoom(float deltaTime)
    {
        if (buildingPlacer.IsPlacing)
            return;

        InputAxis axis = orbitalFollow.RadialAxis;

        float targetZoomSpeed = 0f;

        if (Mathf.Abs(scrollInput.y) > 0.01f)
        {
            targetZoomSpeed = zoomSpeed * scrollInput.y;
        }

        currentZoomSpeed = Mathf.Lerp(currentZoomSpeed, targetZoomSpeed, zoomSmoothing * deltaTime);

        axis.Value -= currentZoomSpeed;
        axis.Value = Mathf.Clamp(axis.Value, axis.Range.x, axis.Range.y);

        orbitalFollow.RadialAxis = axis;
    }
}