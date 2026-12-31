using UnityEngine;
using UnityEngine.UI;

// Use the same UI Image rendering path as the progress bars and buttons.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class LabStar : Image
{
    static Sprite sharedStar;

    protected override void Awake()
    {
        base.Awake();
        if (!Application.isPlaying) return;
        if (sharedStar == null)
            sharedStar = CreateStar();
        sprite = sharedStar;
        useSpriteMesh = true;
        raycastTarget = false;
    }

    static Sprite CreateStar()
    {
        // A white sprite with a ten-point outline can be tinted for either state.
        var texture = Texture2D.whiteTexture;
        var star = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
            new Vector2(.5f, .5f), 100, 0, SpriteMeshType.FullRect);
        star.name = "Lab rating star";
        star.hideFlags = HideFlags.HideAndDontSave;
        var vertices = new Vector2[11];
        var triangles = new ushort[30];
        Vector2 center = new Vector2(texture.width, texture.height) * .5f;
        vertices[0] = center;
        for (int i = 0; i < 10; i++)
        {
            float angle = i * Mathf.PI / 5;
            Vector2 direction = new Vector2(Mathf.Sin(angle), Mathf.Cos(angle));
            vertices[i + 1] = center + direction * center.x * (i % 2 == 0 ? .98f : .47f);
            triangles[3 * i + 1] = (ushort)(i + 1);
            triangles[3 * i + 2] = (ushort)((i + 1) % 10 + 1);
        }
        star.OverrideGeometry(vertices, triangles);
        return star;
    }
}
