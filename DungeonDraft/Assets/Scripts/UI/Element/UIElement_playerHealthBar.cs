using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIElement_playerHealthBar : UIElement_base
{
    public class Data : IUIElementData
    {
        public PlayerEntity player;
    }

    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;

    private PlayerEntity player;

    public override void Initialize(IUIElementData data)
    {
        if (data is Data healthData)
            player = healthData.player;

        base.Initialize(data);

        if (player != null)
            OnHealthChanged(player.CurrentHp, player.MaxHp);
    }

    protected override void AddEvent()
    {
        if (player != null)
            player.onHealthChanged += OnHealthChanged;
    }

    protected override void RemoveEvent()
    {
        if (player != null)
            player.onHealthChanged -= OnHealthChanged;
    }

    private void OnHealthChanged(float current, float max)
    {
        hpSlider.maxValue = max;
        hpSlider.value = current;
        hpText.text = $"{current:F0} / {max:F0}";
    }

    protected override void FillComponents()
    {
        base.FillComponents();
        AutoFill(ref hpSlider, "Slider");
        AutoFill(ref hpText, "TMP_Text");
    }

    public void OnDestroy()
    {
        RemoveEvent();
    }
}
