using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SManager : MonoBehaviour
{
    public const string SelectedLevelKey = "Runner.SelectedLevel";

    int selectedLevel = 1;
    TMP_Text levelChoiceText;

    void Start()
    {
        selectedLevel = Mathf.Clamp(PlayerPrefs.GetInt(SelectedLevelKey, 1), 1, 3);
        CreateLevelChoice();
        UpdateLevelChoiceText();
    }

   public void IdzDoSceny()
    {
        PlayerPrefs.SetInt(SelectedLevelKey, selectedLevel);
        PlayerPrefs.Save();
        SceneManager.LoadScene (1);
    }
    
    public void Wyjdz()
    {
        Debug.Log("Wyjście z gry");
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    public void IdzInstrukca()

    {
         SceneManager.LoadScene (2);  
    }

     public void IdzMenu()

    {
         SceneManager.LoadScene (0);  
    }

    void CreateLevelChoice()
    {
        Canvas canvas = FindFirstObjectByType<Canvas>();
        Transform menuPanel = canvas != null ? canvas.transform.Find("Panel") : null;
        if (menuPanel == null)
        {
            return;
        }

        GameObject selector = new GameObject("Level Selector", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        RectTransform selectorRect = selector.GetComponent<RectTransform>();
        selectorRect.SetParent(menuPanel, false);
        selectorRect.anchorMin = new Vector2(0.5f, 0.5f);
        selectorRect.anchorMax = new Vector2(0.5f, 0.5f);
        selectorRect.pivot = new Vector2(0.5f, 0.5f);
        selectorRect.anchoredPosition = new Vector2(1f, 35f);
        selectorRect.sizeDelta = new Vector2(200f, 32f);

        Image background = selector.GetComponent<Image>();
        background.color = new Color(0.02f, 0.08f, 0.14f, 0.88f);
        Button button = selector.GetComponent<Button>();
        button.targetGraphic = background;
        button.onClick.AddListener(CycleSelectedLevel);

        GameObject label = new GameObject("Level Choice Label", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(selectorRect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(4f, 0f);
        labelRect.offsetMax = new Vector2(-4f, 0f);

        levelChoiceText = label.GetComponent<TextMeshProUGUI>();
        if (levelChoiceText.font == null && TMP_Settings.defaultFontAsset != null)
        {
            levelChoiceText.font = TMP_Settings.defaultFontAsset;
        }
        levelChoiceText.fontSize = 14f;
        levelChoiceText.alignment = TextAlignmentOptions.Center;
        levelChoiceText.enableWordWrapping = false;
        levelChoiceText.raycastTarget = false;
    }

    void CycleSelectedLevel()
    {
        selectedLevel = selectedLevel % 3 + 1;
        UpdateLevelChoiceText();
    }

    void UpdateLevelChoiceText()
    {
        if (levelChoiceText != null)
        {
            levelChoiceText.text = "POZIOM ALERTU " + selectedLevel;
            switch (selectedLevel)
            {
                case 1:
                    levelChoiceText.color = Color.yellow;
                    break;
                case 2:
                    levelChoiceText.color = new Color(1f, 0.5f, 0f, 1f);
                    break;
                default:
                    levelChoiceText.color = Color.red;
                    break;
            }
        }
    }

}
