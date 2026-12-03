using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShieldHud : MonoBehaviour
{
    static readonly Color ReadyColor = new Color(0.35f, 0.91f, 1f, 1f);
    static readonly Color CooldownColor = new Color(0.95f, 0.2f, 0.24f, 1f);

    Gracz player;
    TMP_Text statusText;
    Slider meterSlider;
    Image meterFill;

    public void Initialize(Gracz shieldPlayer, Canvas canvas)
    {
        player = shieldPlayer;

        GameObject panel = new GameObject("Shield HUD", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform panelRect = panel.GetComponent<RectTransform>();
        panelRect.SetParent(canvas.transform, false);
        panelRect.anchorMin = new Vector2(0.5f, 1f);
        panelRect.anchorMax = new Vector2(0.5f, 1f);
        panelRect.pivot = new Vector2(0.5f, 1f);
        panelRect.anchoredPosition = new Vector2(0f, -18f);
        panelRect.sizeDelta = new Vector2(230f, 48f);

        Image panelImage = panel.GetComponent<Image>();
        panelImage.color = new Color(0.025f, 0.07f, 0.1f, 0.76f);
        panelImage.raycastTarget = false;

        GameObject label = new GameObject("Shield Status", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        RectTransform labelRect = label.GetComponent<RectTransform>();
        labelRect.SetParent(panelRect, false);
        labelRect.anchorMin = new Vector2(0f, 0.3f);
        labelRect.anchorMax = new Vector2(1f, 1f);
        labelRect.offsetMin = new Vector2(10f, 0f);
        labelRect.offsetMax = new Vector2(-10f, -3f);

        statusText = label.GetComponent<TextMeshProUGUI>();
        if (statusText.font == null && TMP_Settings.defaultFontAsset != null)
        {
            statusText.font = TMP_Settings.defaultFontAsset;
        }
        statusText.fontSize = 14f;
        statusText.fontStyle = FontStyles.Bold;
        statusText.alignment = TextAlignmentOptions.Center;
        statusText.enableWordWrapping = false;
        statusText.raycastTarget = false;

        GameObject meter = new GameObject("Shield Slider", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Slider));
        RectTransform meterRect = meter.GetComponent<RectTransform>();
        meterRect.SetParent(panelRect, false);
        meterRect.anchorMin = new Vector2(0.07f, 0.18f);
        meterRect.anchorMax = new Vector2(0.93f, 0.18f);
        meterRect.pivot = new Vector2(0.5f, 0.5f);
        meterRect.sizeDelta = new Vector2(0f, 5f);
        Image meterBackground = meter.GetComponent<Image>();
        meterBackground.color = new Color(0.2f, 0.34f, 0.39f, 0.8f);
        meterBackground.raycastTarget = false;

        GameObject fill = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        RectTransform fillRect = fill.GetComponent<RectTransform>();
        fillRect.SetParent(meterRect, false);
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = Vector2.one;
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        meterFill = fill.GetComponent<Image>();
        meterFill.raycastTarget = false;

        meterSlider = meter.GetComponent<Slider>();
        meterSlider.interactable = false;
        meterSlider.transition = Selectable.Transition.None;
        meterSlider.navigation = new Navigation { mode = Navigation.Mode.None };
        meterSlider.minValue = 0f;
        meterSlider.maxValue = 1f;
        meterSlider.targetGraphic = meterBackground;
        meterSlider.fillRect = fillRect;

        Refresh();
    }

    public void Refresh()
    {
        if (player == null || statusText == null || meterSlider == null || meterFill == null)
        {
            return;
        }

        if (player.IsShieldActive)
        {
            float duration = Mathf.Max(player.shieldDuration, 0.001f);
            statusText.text = "SHIELD    ACTIVE";
            statusText.color = ReadyColor;
            meterFill.color = ReadyColor;
            meterSlider.SetValueWithoutNotify(Mathf.Clamp01(player.ShieldTimeRemaining / duration));
        }
        else if (player.ShieldCooldownRemaining > 0f)
        {
            float cooldown = Mathf.Max(player.shieldCooldown, 0.001f);
            statusText.text = "SHIELD    RECHARGING";
            statusText.color = CooldownColor;
            meterFill.color = CooldownColor;
            meterSlider.SetValueWithoutNotify(Mathf.Clamp01(1f - player.ShieldCooldownRemaining / cooldown));
        }
        else
        {
            statusText.text = "SHIELD    READY  [R]";
            statusText.color = ReadyColor;
            meterFill.color = ReadyColor;
            meterSlider.SetValueWithoutNotify(1f);
        }
    }
}
