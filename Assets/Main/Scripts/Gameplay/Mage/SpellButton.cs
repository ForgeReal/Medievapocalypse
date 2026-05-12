using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class SpellButton : MonoBehaviour
{
    [SerializeField] private SpellBase spell;
    [SerializeField] private TextMeshProUGUI infoPanel;
    [SerializeField] private Image cooldownOverlay; 


    // Настройки дыхания текста
    private Tween tween;
    public Tween Tween => tween;
    private float minAlpha = 0.3f;
    private float maxAlpha = 1f;
    private float totalDuration = 3f;
    private int breaths = 2;
    private Ease fadeOutEase = Ease.InQuad;
    private Ease fadeInEase = Ease.OutQuad;

    private Button button;

    private void Start()
    {
        button = GetComponent<Button>();

        if (cooldownOverlay != null)
            cooldownOverlay.fillAmount = 0f;
    }

    private void Update()
    {
        float remaining = SpellRunner.Instance.GetRemainingCooldown();
        bool isOnCooldown = !SpellRunner.Instance.IsReady();

        if (isOnCooldown)
        {
            float fillAmount = remaining / spell.cooldown;

            if (cooldownOverlay != null)
                cooldownOverlay.fillAmount = fillAmount;

            if (button != null)
                button.interactable = false;
        }
        else
        {
            if (cooldownOverlay != null && cooldownOverlay.fillAmount > 0)
                cooldownOverlay.fillAmount = 0f;

            if (button != null && !button.interactable)
                button.interactable = true;
        }
    }

    public void OnClick()
    {
        if (!MageTowerManager.IsBuilt)
        {
            InfoPanelActive();
            return;
        }

        // Проверяем кулдауна
        if (!SpellRunner.Instance.IsReady())
        {
            return;
        }

        SpellManager.Instance.SelectSpell(spell);
    }

    private void InfoPanelActive()
    {
        infoPanel.gameObject.SetActive(true);

        Color color = infoPanel.color;
        color.a = maxAlpha;
        infoPanel.color = color;

        float singleBreathDuration = totalDuration / breaths;

        tween = DOTween.Sequence()
            .Append(infoPanel.DOFade(minAlpha, singleBreathDuration / 2f).SetEase(fadeOutEase))
            .Append(infoPanel.DOFade(maxAlpha, singleBreathDuration / 2f).SetEase(fadeInEase))
            .SetLoops(breaths, LoopType.Restart)
            .OnComplete(() =>
            {
                infoPanel.gameObject.SetActive(false);
            });
    }

    private void OnDestroy()
    {
        tween?.Kill();
    }
}