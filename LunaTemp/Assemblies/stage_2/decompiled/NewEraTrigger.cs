using System.Collections;
using GamePlay.Entities;
using GamePlay.Items;
using UnityEngine;
using UnityEngine.Events;

public class NewEraTrigger : ItemUnit
{
	public bool WaitForTrigger;

	public UnityEvent OnTrigger;

	[Header("End Game Settings")]
	[SerializeField]
	private AudioClipName hitByWheelSfx = AudioClipName.None;

	[SerializeField]
	private float endGameFallbackDelay = 0.6f;

	private bool _endGameTriggered;

	private Coroutine _fallbackRoutine;

	private new void Awake()
	{
		if (_entityType == EntityType.None || _entityType == EntityType.Item)
		{
			_entityType = EntityType.GateNewEra;
		}
	}

	public override void Initialize()
	{
		if (_entityType == EntityType.None || _entityType == EntityType.Item)
		{
			_entityType = EntityType.GateNewEra;
		}
		base.Initialize();
	}

	protected override void HandleWheelCollision()
	{
		if (!GameplayManager.IsGameStarted)
		{
			return;
		}
		GameplayManager.IsGameStarted = false;
		if (MonoSingleton<SoundManager>.Instance != null && hitByWheelSfx != 0)
		{
			MonoSingleton<SoundManager>.Instance.PlayOneShot(hitByWheelSfx);
		}
		else if (MonoSingleton<SoundManager>.Instance != null)
		{
			MonoSingleton<SoundManager>.Instance.PlayOneShot(AudioClipName.SFX_Level_Complete);
		}
		MonoSingleton<GameplayManager>.Instance.PauseGame();
		if (OnTrigger != null && WaitForTrigger)
		{
			OnTrigger.Invoke();
			if (_fallbackRoutine != null)
			{
				StopCoroutine(_fallbackRoutine);
			}
			_fallbackRoutine = StartCoroutine(FallbackEndGame());
		}
		else
		{
			OnEndGame();
		}
	}

	public void OnEndGame()
	{
		if (!_endGameTriggered)
		{
			_endGameTriggered = true;
			MonoSingleton<GameplayManager>.Instance.EndGame(true);
		}
	}

	private IEnumerator FallbackEndGame()
	{
		float delay = Mathf.Max(0.05f, endGameFallbackDelay);
		yield return new WaitForSeconds(delay);
		if (!_endGameTriggered)
		{
			OnEndGame();
		}
		_fallbackRoutine = null;
	}
}
