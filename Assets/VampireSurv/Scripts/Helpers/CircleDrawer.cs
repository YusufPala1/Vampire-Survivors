using UnityEngine;

public class CircleDrawer : MonoBehaviour
{
    /// <summary>
    /// Belirtilen noktada, verilen yarıçapta 2 saniye görünüp kaybolan bir çember çizer.
    /// </summary>
    public static void DrawCircle(Vector3 center, float radius = 5f, float duration = 2f, Color? color = null, float lineWidth = 0.06f, int segments = 60)
    {
        GameObject circleObj = new GameObject("Temp_CircleEffect");
        circleObj.transform.position = center;

        LineRenderer line = circleObj.AddComponent<LineRenderer>();
        line.useWorldSpace = false;
        line.startWidth = lineWidth;
        line.endWidth = lineWidth;
        line.positionCount = segments + 1;

        // Görünür 2D materyal ve renk ataması
        Color drawColor = color ?? Color.green;
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = drawColor;
        line.endColor = drawColor;

        // Çember noktalarını hesapla
        float angleStep = 360f / segments;
        for (int i = 0; i <= segments; i++)
        {
            float rad = (i * angleStep) * Mathf.Deg2Rad;
            float x = Mathf.Cos(rad) * radius;
            float y = Mathf.Sin(rad) * radius;
            line.SetPosition(i, new Vector3(x, y, 0f));
        }

        // Belirtilen süre sonra sahneden sil
        Destroy(circleObj, duration);
    }
}