using UnityEngine;
using UnityEngine.UI;

public sealed class LabStar : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        float radius = rectTransform.rect.width * .5f;
        mesh.AddVert(Vector3.zero, color, Vector2.zero);
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI / 5;
            var direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            mesh.AddVert(direction * radius * (i % 2 == 0 ? 1 : .48f), color, Vector2.zero);
        }
        for (int i = 0; i < 10; i++)
            mesh.AddTriangle(0, i + 1, (i + 1) % 10 + 1);
    }
}
