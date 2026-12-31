using System.Collections;
using static LabUI;
using UnityEngine;
using UnityEngine.UI;

public sealed class LabWelcomeScreen : MonoBehaviour
{
    RectTransform content, logo;
    CanvasGroup group;
    GameObject menu, intro, guide;
    bool closing;

    public static void Show(GameObject menu)
    {
        var root = Element(menu.transform.parent, "WelcomePanel", 0, 0);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.gameObject.AddComponent<Image>().color = Navy;
        var screen = root.gameObject.AddComponent<LabWelcomeScreen>();
        screen.menu = menu;
        screen.Build(root);
        menu.SetActive(false);
        screen.StartCoroutine(screen.Fade(true));
    }

    void Build(RectTransform root)
    {
        group = root.gameObject.AddComponent<CanvasGroup>();
        content = Element(root, "Safe content", 720, 900);
        intro = Element(content, "Welcome", 720, 900).gameObject;
        logo = Element(intro.transform, "Processor", 260, 210, 295);
        logo.gameObject.AddComponent<LabProcessorIcon>().raycastTarget = false;
        Label(intro.transform, "<cspace=8>WELCOME TO</cspace>", 135, 25, Lilac);
        Label(intro.transform, "<b>AR Multithreading</b>", 58, 68, Color.white);
        Label(intro.transform, "<b>Lab</b>", -16, 68, Cyan);
        Label(intro.transform, "Explore concurrent threads in AR", -100, 32, Color.white);
        ActionButton(intro.transform, "Get Started", -218, true, Enter);
        ActionButton(intro.transform, "How to Use", -330, false, () => ShowGuide(true));

        guide = Element(content, "Instructions", 720, 900).gameObject;
        Label(guide.transform, "<b>How to Use</b>", 358, 60, Color.white);
        Step(230, "01   Choose a module", "Select a topic from the module menu.");
        Step(78, "02   Scan a flat surface", "Move your camera slowly over a table.");
        Step(-74, "03   Place the lab", "Tap a detected surface to place the lab.");
        Step(-226, "04   Run the simulation", "Tap Start to watch the threads execute.");
        ActionButton(guide.transform, "Back", -365, false, () => ShowGuide(false));
        ShowGuide(false);
    }

    void Step(float y, string title, string detail)
    {
        Label(guide.transform, "<b>" + title + "</b>", y, 36, Cyan);
        Label(guide.transform, detail, y - 54, 31, Color.white);
    }

    void ShowGuide(bool show)
    {
        intro.SetActive(!show);
        guide.SetActive(show);
    }

    void LateUpdate()
    {
        Fit(content);
        if (intro.activeSelf)
            logo.anchoredPosition = Vector2.up * (295 + 9 * Mathf.Sin(Time.unscaledTime * 2));
    }

    void Enter()
    {
        if (closing) return;
        closing = true;
        menu.SetActive(true);
        StartCoroutine(Fade(false));
    }

    IEnumerator Fade(bool entering)
    {
        group.interactable = false;
        float duration = entering ? .45f : .28f;
        for (float t = 0; t < duration; t += Time.unscaledDeltaTime)
        {
            float alpha = Mathf.SmoothStep(0, 1, t / duration);
            group.alpha = entering ? alpha : 1 - alpha;
            yield return null;
        }
        group.alpha = entering ? 1 : 0;
        if (entering) group.interactable = true;
        else Destroy(gameObject);
    }
}
