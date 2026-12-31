using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static LabUI;
using static LabProgress;

public sealed class LabDashboard : MonoBehaviour
{
    enum Page { Modules, ConfirmReset, Score, Achievement }
    static readonly string[] Titles = { "", "Thread Lifecycle", "Concurrent Execution",
        "Race Conditions", "Mutex & Critical Section", "Semaphores" };
    static readonly Color Panel = new Color32(29, 33, 65, 255);
    ModuleSelectionManager manager;
    RectTransform content;
    Page page;
    int resultId, score;
    bool wide;
    float started;
    bool animating;
    System.Action retryQuiz;
    readonly RectTransform[] fills = new RectTransform[Count + 1];

    public static GameObject Create(Transform parent, ModuleSelectionManager manager)
    {
        var root = Element(parent, "Learning Progress", 0, 0);
        root.gameObject.SetActive(false);
        root.anchorMin = Vector2.zero;
        root.anchorMax = Vector2.one;
        root.gameObject.AddComponent<Image>().color = Navy;
        var dashboard = root.gameObject.AddComponent<LabDashboard>();
        dashboard.manager = manager;
        // Results arrive while the menu is hidden during a simulation.
        LabProgress.Result += dashboard.ShowResult;
        return root.gameObject;
    }

    void OnDestroy() => LabProgress.Result -= ShowResult;
    void OnEnable() => Draw();

    void OnDisable()
    {
        page = Page.Modules;
        retryQuiz = null;
    }

    void ShowResult(int id, int points, System.Action retry)
    {
        resultId = id;
        score = points;
        retryQuiz = retry;
        page = Page.Score;
        transform.SetAsLastSibling();
        gameObject.SetActive(true);
    }

    void ReturnToMenu()
    {
        gameObject.SetActive(false);
        manager.OpenModuleMenu();
    }

    void Navigate(Page next)
    {
        page = next;
        Draw();
    }

    void Draw()
    {
        if (content != null)
        {
            content.gameObject.SetActive(false);
            Destroy(content.gameObject);
        }
        started = Time.unscaledTime;
        animating = page == Page.Modules;
        wide = Screen.safeArea.width > Screen.safeArea.height;
        bool menu = page == Page.Modules;
        content = Element(transform, page.ToString(), menu && wide ? 1320 : 720,
            menu ? (wide ? 710 : 1190) : 840);
        int completed = 0;
        for (int i = 1; i <= Count; i++)
            if (Percent(i) == 100) completed++;

        switch (page)
        {
            case Page.Modules:
                Modules(completed);
                break;
            case Page.ConfirmReset:
                Label(content, "<b>Reset progress?</b>", 200, 54, Color.white);
                Label(content, "This clears all five modules, scores and", 90, 32, Lilac);
                Label(content, "attempts on this device. It cannot be undone.", 42, 30, Lilac);
                ActionButton(content, "Keep Progress", -95, true, () => Navigate(Page.Modules));
                ActionButton(content, "Reset Everything", -210, false, () =>
                {
                    LabProgress.Reset();
                    Navigate(Page.Modules);
                });
                break;
            case Page.Score:
                Results(completed);
                break;
            case Page.Achievement:
                StarsRow(content, 3, 264, 104);
                Label(content, "<b>All modules complete!</b>", 115, 54, Cyan);
                Label(content, "Perfect scores in all five challenges", 26, 34, Color.white);
                Label(content, "15 / 15 stars", -60, 42, Lilac);
                ActionButton(content, "Main Menu", -222, true, ReturnToMenu);
                break;
        }
        Fit(content);
    }

    void Modules(int completed)
    {
        var summary = Element(content, "Summary", 600, 600, wide ? 0 : 360);
        var list = Element(content, "Modules", 676, 650, wide ? 0 : -50);
        if (wide)
        {
            summary.anchoredPosition = Vector2.left * 350;
            list.anchoredPosition = Vector2.right * 300;
        }
        int average = 0;
        for (int i = 1; i <= Count; i++)
        {
            average += Percent(i);
            Card(list, i);
        }
        average /= Count;
        float top = wide ? 252 : 164;
        Label(summary, "<b>Learning Progress</b>", top, 54, Color.white);
        Label(summary, $"<b>{average}%</b>", top - 100, 78, Cyan);
        Bar(summary, 0, top - 166, 520, 14, average);
        Label(summary, $"{completed} of 5 modules completed", top - 218, 31, Lilac);
        var actions = wide ? summary : content;
        float y = wide ? -105 : -414;
        if (completed == Count)
            ActionButton(actions, "View Achievement", y, true, () => Navigate(Page.Achievement));
        else
            ActionButton(actions, "Continue Learning", y, true, () => manager.SelectModule(Resume()));
        ActionButton(actions, "Reset Progress", y - 104, false, () => Navigate(Page.ConfirmReset));
    }

    void Card(Transform list, int id)
    {
        int value = Percent(id);
        var row = Element(list, Titles[id], 660, 118, (3 - id) * 132);
        var image = row.gameObject.AddComponent<Image>();
        image.color = Panel;
        var button = row.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => manager.SelectModule(id));
        var title = Label(row, $"<color=#B9A4FF>{id:00}</color>   <b>{Titles[id]}</b>", 25, 32, Color.white, 608);
        title.alignment = TextAlignmentOptions.Left;
        var badge = Label(row, value == 100 ? "DONE" : value + "%", 25, 28, Cyan, 608);
        badge.alignment = TextAlignmentOptions.Right;
        string status = value switch
        {
            0 => "Not started", 25 => "Simulation started", 50 => "Simulation complete",
            _ => $"Best {Best(id)}/{Total(id)}    Attempts {Attempts(id)}"
        };
        Label(row, status, -17, 25, Lilac, 608).alignment = TextAlignmentOptions.Left;
        StarsRow(row, Stars(Best(id), Total(id)), -15, 29, 246);
        Bar(row, id, -46, 608, 6, value);
    }

    void Bar(Transform parent, int id, float y, float width, float height, int percent)
    {
        var track = Element(parent, "Track", width, height, y);
        track.gameObject.AddComponent<Image>().color = new Color32(59, 64, 106, 255);
        var fill = Element(track, "Progress", width * percent / 100f, height);
        fill.anchorMin = fill.anchorMax = fill.pivot = new Vector2(0, .5f);
        fill.gameObject.AddComponent<Image>().color = percent == 100 || id == 0 ? Cyan : Lilac;
        fills[id] = fill;
    }

    static void StarsRow(Transform parent, int earned, float y, float size, float x = 0)
    {
        for (int i = 0; i < 3; i++)
        {
            var rect = Element(parent, "Star", size, size);
            rect.anchoredPosition = new Vector2(x + (i - 1) * size * 1.3f, y);
            var star = rect.gameObject.AddComponent<LabStar>();
            star.color = i < earned ? new Color32(255, 210, 105, 255) : new Color32(86, 92, 133, 255);
            star.raycastTarget = false;
        }
    }

    void Results(int completed)
    {
        Label(content, $"MODULE   {resultId:00}", 350, 32, Lilac);
        Label(content, score == 5 ? "<b>Perfect score!</b>" : "<b>Challenge results</b>", 270, 58, Color.white);
        StarsRow(content, Stars(score, 5), 153, 83);
        Label(content, $"<b>{score} / 5</b>", 40, 72, Cyan);
        Label(content, $"Best {Best(resultId)}/{Total(resultId)}     Attempts {Attempts(resultId)}", -40, 31, Lilac);
        Label(content, score == 5 ? "Module completed" : "Get 5/5 to earn all three stars.", -102, 32, Color.white);
        bool award = completed == Count && score == 5;
        ActionButton(content, award ? "View Achievement" : score == 5 ? "Next Module" : "Try Again", -220, true, () =>
        {
            if (award) Navigate(Page.Achievement);
            else if (score == 5)
            {
                ReturnToMenu();
                manager.SelectModule(Resume());
            }
            else
            {
                var retry = retryQuiz;
                gameObject.SetActive(false);
                retry();
            }
        });
        ActionButton(content, "Main Menu", -330, false, ReturnToMenu);
    }

    void LateUpdate()
    {
        if (wide != (Screen.safeArea.width > Screen.safeArea.height)) Draw();
        Fit(content);
        if (!animating) return;
        float t = Mathf.SmoothStep(0, 1, (Time.unscaledTime - started) / .65f);
        animating = t < 1;
        foreach (var fill in fills) fill.localScale = new Vector3(t, 1, 1);
    }
}
