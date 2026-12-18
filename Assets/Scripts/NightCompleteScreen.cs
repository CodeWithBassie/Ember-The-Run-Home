using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NightCompleteScreen : MonoBehaviour
{
    [Header("Assign in Inspector")]
    public GameObject nightCompletePanel;   // drag NightCompletePanel here
    public TMP_Text titleText;              // drag NightCompleteTitle here
    public TMP_Text scoreText;              // drag ScoreText here
        public Image[] starImages;              // drag Star1, Star2, Star3 here
    public Button continueButton;           // drag ContinueButton here

    [Header("Look")]
    public float fadeInSeconds = 1.5f;
    public Color starOnColor = new Color(1f, 0.8f, 0.2f);
    public Color starOffColor = new Color(0.25f, 0.25f, 0.25f);

    bool shown = false;
    CanvasGroup group;
    Sprite starSprite;

    void Start()
    {
        // Draw a star shape and give it to the three star images
        starSprite = MakeStarSprite();
        foreach (Image img in starImages)
        {
            if (img == null) continue;
            img.sprite = starSprite;
            img.preserveAspect = true;
            img.color = starOffColor;
        }

        if (nightCompletePanel != null)
        {
            group = nightCompletePanel.GetComponent<CanvasGroup>();
            nightCompletePanel.SetActive(false);
        }

        if (continueButton != null)
            continueButton.onClick.AddListener(Continue);
    }

    public void Show(int night)
    {
        if (shown || nightCompletePanel == null) return;
        shown = true;

        // Freeze the game
        Time.timeScale = 0f;
        PlayerMovement pm = FindAnyObjectByType<PlayerMovement>();
        if (pm != null) pm.enabled = false;

        // Hide the HUD
        TitleScreen ts = FindAnyObjectByType<TitleScreen>();
        if (ts != null && ts.hudPanel != null) ts.hudPanel.SetActive(false);

        // Fill in the numbers
        int score = 0, collected = 0, available = 0, closeCalls = 0, stars = 1;
        ScoreManager sm = ScoreManager.Instance;
        if (sm != null)
        {
            score = sm.Score;
            collected = sm.FirefliesCollected;
            available = sm.FirefliesAvailable;
            closeCalls = sm.CloseCalls;
            stars = sm.Stars;
        }

        if (titleText != null) titleText.text = "Night " + night + " Complete";
        if (scoreText != null) scoreText.text = "Score: " + score;
        

        for (int i = 0; i < starImages.Length; i++)
        {
            if (starImages[i] != null)
                starImages[i].color = (i < stars) ? starOnColor : starOffColor;
        }

        if (group != null) group.alpha = 0f;
        nightCompletePanel.SetActive(true);
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        for (float t = 0f; t < fadeInSeconds; t += Time.unscaledDeltaTime)
        {
            if (group != null) group.alpha = t / fadeInSeconds;
            yield return null;
        }
        if (group != null) group.alpha = 1f;
    }

    void Continue()
    {
        shown = false;
        if (nightCompletePanel != null) nightCompletePanel.SetActive(false);

        // Show the HUD again
        TitleScreen ts = FindAnyObjectByType<TitleScreen>();
        if (ts != null && ts.hudPanel != null) ts.hudPanel.SetActive(true);
    }

    // Draws a 5-pointed star as a picture
    static Sprite MakeStarSprite()
    {
        int size = 128;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;

        Vector2 centre = new Vector2(size / 2f, size / 2f);
        float outer = size * 0.48f;
        float inner = outer * 0.4f;

        Vector2[] points = new Vector2[10];
        for (int i = 0; i < 10; i++)
        {
            float angle = Mathf.PI / 2f + i * Mathf.PI / 5f;
            float radius = (i % 2 == 0) ? outer : inner;
            points[i] = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
        }

        Color[] pixels = new Color[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                int hits = 0;
                for (int sy = 0; sy < 2; sy++)
                    for (int sx = 0; sx < 2; sx++)
                    {
                        Vector2 p = new Vector2(x + 0.25f + 0.5f * sx, y + 0.25f + 0.5f * sy);
                        if (InsidePolygon(p, points)) hits++;
                    }

                pixels[y * size + x] = new Color(1f, 1f, 1f, hits / 4f);
            }
        }

        tex.SetPixels(pixels);
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
    }

    static bool InsidePolygon(Vector2 p, Vector2[] poly)
    {
        bool inside = false;
        for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
        {
            bool crosses = (poly[i].y > p.y) != (poly[j].y > p.y);
            if (crosses)
            {
                float xAtY = (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x;
                if (p.x < xAtY) inside = !inside;
            }
        }
        return inside;
    }
}