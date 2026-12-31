using UnityEngine;
using UnityEngine.UI;

// Isometric processor drawn in local UI coordinates.
public sealed class LabProcessorIcon : MaskableGraphic
{
    protected override void OnPopulateMesh(VertexHelper mesh)
    {
        mesh.Clear();
        Color cyan = new Color32(83, 237, 241, 255);
        Color violet = new Color32(141, 104, 250, 255);
        Color blue = new Color32(48, 68, 164, 255);

        void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color tint)
        {
            int i = mesh.currentVertCount;
            foreach (var point in new[] { a, b, c, d })
                mesh.AddVert(point, tint, Vector2.zero);
            mesh.AddTriangle(i, i + 1, i + 2);
            mesh.AddTriangle(i, i + 2, i + 3);
        }

        void Tile(float radius, float y, float depth, Color top)
        {
            Vector2 left = new(-radius, y), right = new(radius, y);
            Vector2 front = new(0, y - radius * .55f), back = new(0, y + radius * .55f);
            Vector2 drop = Vector2.down * depth;
            Quad(left, front, front + drop, left + drop, blue);
            Quad(front, right, right + drop, front + drop, violet);
            Quad(left, back, right, front, top);
        }

        for (int x = -1; x <= 1; x += 2)
        for (int y = -1; y <= 1; y += 2)
        for (int pin = 0; pin < 5; pin++)
        {
            float offset = 16 + 16 * pin;
            Vector2 a = new(x * offset, y * (96 - offset) * .55f);
            Vector2 b = a + new Vector2(x * 26, y * 14);
            Vector2 edge = new(x * 5, -y * 3);
            Quad(a, b, b + edge, a + edge, cyan);
        }
        Tile(102, 10, 21, cyan);
        Tile(91, 11, 2, new Color32(24, 33, 83, 255));
        Tile(60, 31, 19, violet);
        Tile(44, 33, 3, cyan);
    }
}
