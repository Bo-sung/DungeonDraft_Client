using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MinionHealthBarView : MonoBehaviour
{
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Vector3 worldOffset = new Vector3(0, 2f, 0);

    private MinionEntity target;
    private Camera targetCamera;
    private RectTransform rectTransform;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
            rectTransform = gameObject.AddComponent<RectTransform>();

        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void Initialize(MinionEntity minion, Camera camera)
    {
        target = minion;
        targetCamera = camera;

        if (target == null)
        {
            DLog.Error("[MinionHealthBarView] MinionEntity가 null");
            Destroy(gameObject);
            return;
        }

        target.onHealthChanged += OnHealthChanged;
        target.onDeath += OnTargetDeath;

        OnHealthChanged(target.CurrentHp, target.MaxHp);
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            Cleanup();
            return;
        }

        Vector3 worldPos = target.transform.position + worldOffset;
        Vector3 screenPos = targetCamera.WorldToScreenPoint(worldPos);

        if (screenPos.z < 0)
        {
            canvasGroup.alpha = 0f;
        }
        else
        {
            canvasGroup.alpha = 1f;
            rectTransform.position = screenPos;
        }
    }

    private void OnHealthChanged(float current, float max)
    {
        hpSlider.maxValue = max;
        hpSlider.value = current;
        hpText.text = $"{current:F0} / {max:F0}";
    }

    private void OnTargetDeath()
    {
        if(gameObject.activeInHierarchy)
            StartCoroutine(DelayedCleanup(1.5f));
    }

    private System.Collections.IEnumerator DelayedCleanup(float delay)
    {
        yield return new WaitForSeconds(delay);
        Cleanup();
    }

    private void Cleanup()
    {
        if (target != null)
        {
            target.onHealthChanged -= OnHealthChanged;
            target.onDeath -= OnTargetDeath;
            target = null;
        }

        StopAllCoroutines();
    }

    /// <summary>풀에 반환되기 전에 호출 (재사용 준비)</summary>
    public void ResetForPool()
    {
        Cleanup();
        gameObject.SetActive(false);
    }
}
