using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;

[DefaultExecutionOrder(100)]
[DisallowMultipleComponent]
public class GoldAmountText : MonoBehaviour
{
	private enum CurrencyKind
	{
		Gold,
		Gem
	}

	[SerializeField]
	private TMP_Text goldText;

	[SerializeField]
	private string format = "{0}";

	[SerializeField]
	private bool useThousandsSeparator = true;

	[SerializeField]
	private CurrencyKind currencyKind = CurrencyKind.Gold;

	private Coroutine initializeRoutine;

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

	private IEnumerator InitializeAfterFrames()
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
		GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
		if (!(manager == null))
		{
			manager.OnGoldChanged = (UnityAction<int>)Delegate.Remove(manager.OnGoldChanged, new UnityAction<int>(HandleAmountChanged));
			manager.OnGemChanged = (UnityAction<int>)Delegate.Remove(manager.OnGemChanged, new UnityAction<int>(HandleAmountChanged));
			switch (currencyKind)
			{
			case CurrencyKind.Gold:
				manager.OnGoldChanged = (UnityAction<int>)Delegate.Combine(manager.OnGoldChanged, new UnityAction<int>(HandleAmountChanged));
				break;
			case CurrencyKind.Gem:
				manager.OnGemChanged = (UnityAction<int>)Delegate.Combine(manager.OnGemChanged, new UnityAction<int>(HandleAmountChanged));
				break;
			}
		}
	}

	private void Unsubscribe()
	{
		GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
		if (!(manager == null))
		{
			manager.OnGoldChanged = (UnityAction<int>)Delegate.Remove(manager.OnGoldChanged, new UnityAction<int>(HandleAmountChanged));
			manager.OnGemChanged = (UnityAction<int>)Delegate.Remove(manager.OnGemChanged, new UnityAction<int>(HandleAmountChanged));
		}
	}

	private void RefreshFromManager()
	{
		GameplayManager manager = MonoSingleton<GameplayManager>.Instance;
		if (!(manager == null))
		{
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
	}

	private void HandleAmountChanged(int amount)
	{
		if (!(goldText == null))
		{
			string value = (useThousandsSeparator ? amount.ToString("N0") : amount.ToString());
			goldText.text = string.Format(format, value);
		}
	}
}
