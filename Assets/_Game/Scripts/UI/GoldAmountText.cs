using TMPro;
using UnityEngine;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class GoldAmountText : MonoBehaviour
{
    [SerializeField] private TMP_Text goldText;
    [SerializeField] private string format = "{0}";
    [SerializeField] private bool useThousandsSeparator = true;
    [SerializeField] private CurrencyKind currencyKind = CurrencyKind.Gold;

    private enum CurrencyKind
    {
        Gold,
        Gem
    }

    private void Awake()
    {
        if (goldText == null)
        {
            goldText = GetComponent<TMP_Text>();
        }

        if (goldText == null)
        {
            goldText = GetComponentInChildren<TMP_Text>(true);
        }
    }

    private Coroutine initializeRoutine;

    private void OnEnable()
    {
        initializeRoutine = StartCoroutine(InitializeAfterFrames());
    }

    private void OnDisable()
    {
        if (initializeRoutine != null)
        {
            StopCoroutine(initializeRoutine);
            initializeRoutine = null;
        }

        Unsubscribe();
    }

    private System.Collections.IEnumerator InitializeAfterFrames()
    {
        yield return null;
        yield return null;
        yield return null;

        Subscribe();
        RefreshFromManager();
        initializeRoutine = null;
    }

    private void Subscribe()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.OnGoldChanged -= HandleAmountChanged;
        manager.OnGemChanged -= HandleAmountChanged;

        switch (currencyKind)
        {
            case CurrencyKind.Gold:
                manager.OnGoldChanged += HandleAmountChanged;
                break;
            case CurrencyKind.Gem:
                manager.OnGemChanged += HandleAmountChanged;
                break;
        }
    }

    private void Unsubscribe()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        manager.OnGoldChanged -= HandleAmountChanged;
        manager.OnGemChanged -= HandleAmountChanged;
    }

    private void RefreshFromManager()
    {
        var manager = GameplayManager.Instance;
        if (manager == null)
        {
            return;
        }

        switch (currencyKind)
        {
            case CurrencyKind.Gold:
                HandleAmountChanged(manager.Gold);
                break;
            case CurrencyKind.Gem:
                HandleAmountChanged(manager.Gem);
                break;
        }
    }

    private void HandleAmountChanged(int amount)
    {
        if (goldText == null)
        {
            return;
        }

        string value = useThousandsSeparator ? amount.ToString("N0") : amount.ToString();
        goldText.text = string.Format(format, value);
    }
}
