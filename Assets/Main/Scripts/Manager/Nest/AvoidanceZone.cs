using UnityEngine;

public class AvoidanceZone : MonoBehaviour
{
    [Header("Настройки зоны избегания")]
    [SerializeField] private float avoidanceRadius = 3f; // Радиус, в котором нельзя спавнить
    [SerializeField] private bool ignoreYAxis = true; // Игнорировать ось Y (для 2D или плоских миров)

    [Header("Визуализация")]
    [SerializeField] private bool showGizmo = true;
    [SerializeField] private Color gizmoColor = Color.red;
    [SerializeField] private bool showFilledCircle = true; // Показывать залитый круг
    [SerializeField] private float gizmoAlpha = 0.3f; // Прозрачность заливки

    /// <summary>
    /// Проверяет, находится ли точка внутри зоны избегания
    /// </summary>
    public bool IsPointInsideZone(Vector3 point)
    {
        if (ignoreYAxis)
        {
            // Игнорируем разницу по Y, проверяем только XZ плоскость
            Vector3 pointXZ = new Vector3(point.x, transform.position.y, point.z);
            Vector3 centerXZ = new Vector3(transform.position.x, transform.position.y, transform.position.z);
            float distance = Vector3.Distance(pointXZ, centerXZ);
            return distance < avoidanceRadius;
        }
        else
        {
            // Полная 3D проверка
            float distance = Vector3.Distance(point, transform.position);
            return distance < avoidanceRadius;
        }
    }

    void OnDrawGizmos()
    {
        if (!showGizmo) return;

        Vector3 center = transform.position;

        if (ignoreYAxis)
        {
            // Рисуем круг на плоскости XZ
            Gizmos.color = gizmoColor;
            DrawCircle(center, avoidanceRadius);

            // Рисуем залитый круг для наглядности
            if (showFilledCircle)
            {
                Color filledColor = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, gizmoAlpha);
                Gizmos.color = filledColor;
                DrawFilledCircle(center, avoidanceRadius);
            }

            // Рисуем вертикальные линии для объема (опционально)
            Gizmos.color = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, 0.5f);
            DrawVerticalLines(center, avoidanceRadius);
        }
        else
        {
            // Полная 3D сфера
            Gizmos.color = gizmoColor;
            Gizmos.DrawWireSphere(center, avoidanceRadius);

            if (showFilledCircle)
            {
                Color filledColor = new Color(gizmoColor.r, gizmoColor.g, gizmoColor.b, gizmoAlpha);
                Gizmos.color = filledColor;
                Gizmos.DrawSphere(center, avoidanceRadius);
            }
        }
    }

    void DrawCircle(Vector3 center, float radius)
    {
        int segments = 48;
        float angle = 0f;
        Vector3 prevPoint = center + new Vector3(radius, 0, 0);

        for (int i = 1; i <= segments; i++)
        {
            angle = i * 2 * Mathf.PI / segments;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            Vector3 newPoint = center + new Vector3(x, 0, z);
            Gizmos.DrawLine(prevPoint, newPoint);
            prevPoint = newPoint;
        }
    }

    void DrawFilledCircle(Vector3 center, float radius)
    {
        int segments = 36;
        Vector3[] vertices = new Vector3[segments + 2];

        vertices[0] = center;
        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2 * Mathf.PI / segments;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            vertices[i + 1] = center + new Vector3(x, 0, z);
        }

        for (int i = 1; i <= segments; i++)
        {
            Gizmos.DrawLine(vertices[0], vertices[i]);
            Gizmos.DrawLine(vertices[i], vertices[i + 1]);
        }
    }

    void DrawVerticalLines(Vector3 center, float radius)
    {
        int segments = 8;
        float height = 2f; // Высота вертикальных линий для визуализации

        for (int i = 0; i <= segments; i++)
        {
            float angle = i * 2 * Mathf.PI / segments;
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;
            Vector3 pointOnCircle = center + new Vector3(x, 0, z);

            Vector3 topPoint = pointOnCircle + Vector3.up * height;
            Vector3 bottomPoint = pointOnCircle - Vector3.up * height;

            Gizmos.DrawLine(pointOnCircle, topPoint);
            Gizmos.DrawLine(pointOnCircle, bottomPoint);
        }
    }

    void OnValidate()
    {
        // Проверка валидности радиуса
        if (avoidanceRadius < 0)
            avoidanceRadius = 0;

        if (gizmoAlpha < 0)
            gizmoAlpha = 0;
        if (gizmoAlpha > 1)
            gizmoAlpha = 1;
    }
}