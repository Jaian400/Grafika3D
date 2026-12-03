using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GeneratorPodloza : MonoBehaviour
{
    public Camera kameraGlowne;
    public Transform punktStartowy;                 // Punkt, od ktorego rozpocznie sie generowanie naszego podloza
    public KafelekPlatformy prefabKafelka;
    public float predkoscRuchu = 40;
    public int liczbaWstepnychKafelkow = 15;       // Ile kafelkow ma byc wygenerowanych na starcie naszej gry
    public int kafelkiBezPrzeszkod = 3;            // Ile pierwszych kafelkow ma byc bez przeszkod

    List<KafelekPlatformy> wygenerowaneKafelki = new List<KafelekPlatformy>();
    int indeksKafelkaDoAktywacji = -1;

    [HideInInspector]                             //Zmienna musi byc publiczna, ale nie chcemy zeby podczas projektowania gry przypadkiem zmienic ja w Inspectorze UNITY
    public bool graSkonczona = false;
    static bool graRozpoczeta = true;
    float wynik = 0;
    public static GeneratorPodloza instancja;
    public static bool GraRozpoczeta => graRozpoczeta;

    [Header("Automatyczna zmiana")]
    public int progWynikuDoZmianySceny = 1000;          
    public string nazwaKolejnejSceny;                   
    bool scenaJuzZmieniona = false;                     

    [Header("UI (TextMeshPro)")]
    public TextMeshProUGUI wynikTextMesh;
    public TextMeshProUGUI startTextMesh;
    public TextMeshProUGUI koniecGryTextMesh;

    void Start()
    {
        instancja = this;
        graRozpoczeta = true;

        Vector3 pozycjaGenerowania = punktStartowy.position;
        int tymczasoweKafelkiBezPrzeszkod = kafelkiBezPrzeszkod;

        for (int i = 0; i < liczbaWstepnychKafelkow; i++)
        {
            pozycjaGenerowania -= prefabKafelka.punktStartowy.localPosition;
            KafelekPlatformy kafelek = Instantiate(prefabKafelka, pozycjaGenerowania, Quaternion.identity);

            if (tymczasoweKafelkiBezPrzeszkod > 0)
            {
                kafelek.DezaktywujWszystkiePrzeszkody();
                tymczasoweKafelkiBezPrzeszkod--;
            }
            else
            {
                kafelek.AktywujLosowaPrzeszkode();
            }

            pozycjaGenerowania = kafelek.punktKoncowy.position;
            kafelek.transform.SetParent(transform);
            wygenerowaneKafelki.Add(kafelek);
        }

        StartCoroutine(PokazIntroPoziomu());
        AktualizujUI();
    }

    IEnumerator PokazIntroPoziomu()
    {
        string sceneName = SceneManager.GetActiveScene().name;
        const string scenePrefix = "Platform";
        if (!sceneName.StartsWith(scenePrefix) ||
            !int.TryParse(sceneName.Substring(scenePrefix.Length), out int levelNumber))
        {
            yield break;
        }

        Canvas canvas = FindFirstObjectByType<Canvas>();
        if (canvas == null)
        {
            yield break;
        }

        GameObject bannerObject = new GameObject(
            "Level Intro Banner",
            typeof(RectTransform),
            typeof(CanvasRenderer),
            typeof(TextMeshProUGUI),
            typeof(Outline));
        RectTransform bannerRect = bannerObject.GetComponent<RectTransform>();
        bannerRect.SetParent(canvas.transform, false);
        bannerRect.anchorMin = new Vector2(0.5f, 0.5f);
        bannerRect.anchorMax = new Vector2(0.5f, 0.5f);
        bannerRect.pivot = new Vector2(0.5f, 0.5f);
        bannerRect.anchoredPosition = Vector2.zero;
        bannerRect.sizeDelta = new Vector2(900f, 180f);
        bannerRect.localScale = Vector3.one;
        bannerRect.SetAsLastSibling();

        TextMeshProUGUI bannerText = bannerObject.GetComponent<TextMeshProUGUI>();
        if (bannerText.font == null && TMP_Settings.defaultFontAsset != null)
        {
            bannerText.font = TMP_Settings.defaultFontAsset;
        }
        bannerText.text = "POZIOM " + levelNumber;
        bannerText.fontSize = 84f;
        bannerText.fontStyle = FontStyles.Bold;
        bannerText.alignment = TextAlignmentOptions.Center;
        bannerText.raycastTarget = false;
        bannerText.color = new Color(1f, 0.86f, 0.2f, 1f);

        Outline outline = bannerObject.GetComponent<Outline>();
        outline.effectColor = new Color(0.05f, 0.025f, 0.01f, 0.9f);
        outline.effectDistance = new Vector2(4f, -4f);

        const float duration = 1.1f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float jump = Mathf.Abs(Mathf.Sin(progress * Mathf.PI * 2f));
            bannerRect.anchoredPosition = new Vector2(0f, jump * 48f);
            bannerRect.localScale = Vector3.one * (1f + jump * 0.12f);

            float alpha = progress < 0.72f
                ? 1f
                : Mathf.Lerp(1f, 0f, (progress - 0.72f) / 0.28f);
            bannerText.color = new Color(1f, 0.86f, 0.2f, alpha);

            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }

        Destroy(bannerObject);
    }

    void Update()
    {
        if (!graSkonczona && graRozpoczeta)
        {
            transform.Translate(
                -wygenerowaneKafelki[0].transform.forward *                //wektor kierunku pierwszego kafelka
                Time.deltaTime * (predkoscRuchu + (wynik / 500)),        //czas od ostatniej klatki (umozliwia plynny ruch niezaleznie od FPS)
                Space.World                                                 //predkosc, ktora rosnie wraz z wynikiem = wiekszy wynik, tym szybciej obiekt sie porusza
            );

            wynik += Time.deltaTime * predkoscRuchu;

            if (!scenaJuzZmieniona && progWynikuDoZmianySceny > 0 && wynik >= progWynikuDoZmianySceny)
            {
                scenaJuzZmieniona = true;          // zabezpieczenie przed wywolywaniem sceny w kazdej klatce
                if (!string.IsNullOrEmpty(nazwaKolejnejSceny))
                {
                    SceneManager.LoadScene(nazwaKolejnejSceny);
                }
            }


        }

        if (kameraGlowne.WorldToViewportPoint(wygenerowaneKafelki[0].punktKoncowy.position).z < 0)
        {
            KafelekPlatformy kafelek = wygenerowaneKafelki[0];
            wygenerowaneKafelki.RemoveAt(0);

            kafelek.transform.position =
                wygenerowaneKafelki[wygenerowaneKafelki.Count - 1].punktKoncowy.position
                - kafelek.punktStartowy.localPosition;

            kafelek.RandomizeBackground();
            kafelek.AktywujLosowaPrzeszkode();
            wygenerowaneKafelki.Add(kafelek);
        }

        // if (graSkonczona || !graRozpoczeta)
        // {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                if (graSkonczona)
                {
                    Scene scena = SceneManager.GetActiveScene();
                    //SceneManager.LoadScene(scena.name);
                    SceneManager.LoadScene("TheEnd");
                    PlayerPrefs.SetInt("Wynik gry", (int)wynik);       //zapis wyniku do schowka, dla klucza "Wynik gry"
                    PlayerPrefs.Save();                                //wymuszony zapis na dysku, przerzut miedzy sesjami w Unity

                }
                else
                {
                    graRozpoczeta = true;
                }
            }
        // }

        AktualizujUI();
    }

    void AktualizujUI()
    {
        if (wynikTextMesh != null)
        {
            wynikTextMesh.text = "" + ((int)wynik);
        }

        if (startTextMesh != null)
        {
            startTextMesh.gameObject.SetActive(!graSkonczona && !graRozpoczeta);
            if (!graSkonczona && !graRozpoczeta)
            {
                startTextMesh.text = "SPACJA - START";
            }
        }

        if (koniecGryTextMesh != null)
        {
            koniecGryTextMesh.gameObject.SetActive(graSkonczona);
            if (graSkonczona)
            {
                koniecGryTextMesh.text = "Koniec gry\nTwoj wynik: " + ((int)wynik) + "\nNacisnij SPACJE aby zrestartować";
            }
        }
    }
}
