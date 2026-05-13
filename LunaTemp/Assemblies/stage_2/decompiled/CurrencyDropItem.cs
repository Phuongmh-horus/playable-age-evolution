using System;
using System.Collections;
using GamePlay.Entities;
using GamePlay.Items;
using UnityEngine;

public class CurrencyDropItem : ItemUnit
{
	public CurrencyType Type;

	public float Amount;

	[Header("Playable Settings")]
	[Tooltip("Nếu true: chạm đất sẽ tự claim và despawn.")]
	[SerializeField]
	private bool autoClaimOnGround = true;

	[Tooltip("Giữ nguyên Amount hoặc random thêm (playable dễ tùy biến).")]
	[SerializeField]
	private Vector2 randomBonusRange = Vector2.zero;

	[Header("Sound Effects")]
	[SerializeField]
	private AudioClip claimClip;

	[SerializeField]
	private AudioClipName claimSfx;

	[SerializeField]
	private AudioSource ownAudioSource;

	private static AudioClip _cachedMoneyClip;

	private Vector3 _initialVelocity;

	private float _gravity = 20f;

	[SerializeField]
	private float groundY = 0f;

	private bool _isSimulating;

	private Coroutine _simRoutine;

	public bool canClaim;

	public static event Action<CurrencyType, int> OnClaimed;

	public override void Initialize()
	{
		base.Initialize();
		canClaim = true;
	}

	private new void Awake()
	{
		if (_entityType == EntityType.None)
		{
			_entityType = EntityType.Item;
		}
		if (Type == (CurrencyType)0)
		{
			Type = CurrencyType.Gold;
		}
		if (ownAudioSource == null)
		{
			Debug.LogWarning("[CurrencyDropItem] Missing AudioSource on " + base.name + ". Assign in Inspector.");
		}
		if (claimClip == null)
		{
			if (_cachedMoneyClip == null)
			{
				_cachedMoneyClip = Resources.Load<AudioClip>("Sound/SFX_MoneyCollect");
			}
			claimClip = _cachedMoneyClip;
		}
	}

	protected override void HandleWheelCollision()
	{
		base.HandleWheelCollision();
		ClaimReward();
	}

	public void ClaimReward()
	{
		if (!canClaim)
		{
			return;
		}
		canClaim = false;
		PlayClaimSound();
		int amountInt = Mathf.CeilToInt(Amount);
		GameplayManager gameplayManager = MonoSingleton<GameplayManager>.Instance;
		if (gameplayManager != null)
		{
			switch (Type)
			{
			case CurrencyType.Gold:
				gameplayManager.AddGold(amountInt);
				break;
			case CurrencyType.Cash:
				gameplayManager.AddCash(amountInt);
				break;
			}
		}
		CurrencyDropItem.OnClaimed?.Invoke(Type, amountInt);
		DespawnInterval();
	}

	private void PlayClaimSound()
	{
		AudioClipName sfx = ((claimSfx != 0) ? claimSfx : AudioClipName.SFX_MoneyCollect);
		if (MonoSingleton<SoundManager>.Instance != null)
		{
			MonoSingleton<SoundManager>.Instance.PlayOneShot(sfx);
			return;
		}
		AudioClip clipToUse = claimClip;
		if (clipToUse == null)
		{
			if (_cachedMoneyClip == null)
			{
				_cachedMoneyClip = Resources.Load<AudioClip>("Sound/SFX_MoneyCollect");
			}
			clipToUse = _cachedMoneyClip;
		}
		if (!(clipToUse == null))
		{
			if (ownAudioSource != null)
			{
				ownAudioSource.PlayOneShot(clipToUse, 1f);
				return;
			}
			Camera cam = ((CameraFollow.Instance != null) ? CameraFollow.Instance.GetCamera() : null);
			Vector3 pos = ((cam != null) ? cam.transform.position : base.transform.position);
			AudioSource.PlayClipAtPoint(clipToUse, pos, 1f);
		}
	}

	public void Initialize(Vector3 initialVelocity, float value, bool flyUp = false)
	{
		canClaim = true;
		_initialVelocity = initialVelocity;
		Amount = value;
		if (randomBonusRange != Vector2.zero)
		{
			Amount += UnityEngine.Random.Range(randomBonusRange.x, randomBonusRange.y);
		}
		base.transform.rotation = Quaternion.Euler(Vector3.zero);
		Vector3 p = base.transform.position;
		if (p.y < groundY)
		{
			p.y = groundY;
			base.transform.position = p;
		}
		StopSimulation();
		if (flyUp)
		{
			_isSimulating = true;
			_simRoutine = StartCoroutine(PhysicsSimRoutine());
		}
	}

	public void SetAutoClaimOnGround(bool value)
	{
		autoClaimOnGround = value;
	}

	public void SetClaimType(CurrencyType type)
	{
		Type = type;
	}

	public void SetGroundY(float value)
	{
		groundY = value;
	}

	private IEnumerator PhysicsSimRoutine()
	{
		Vector3 currentVelocity = _initialVelocity;
		Vector3 currentPosition = base.transform.position;
		while (_isSimulating)
		{
			float dt = Time.deltaTime;
			currentVelocity.y -= _gravity * dt;
			currentPosition += currentVelocity * dt;
			if (currentPosition.y <= groundY)
			{
				currentPosition.y = groundY;
				base.transform.position = currentPosition;
				base.transform.rotation = Quaternion.Euler(Vector3.zero);
				_isSimulating = false;
				_simRoutine = null;
				if (autoClaimOnGround)
				{
					ClaimReward();
				}
				yield break;
			}
			base.transform.position = currentPosition;
			yield return null;
		}
		_simRoutine = null;
	}

	private void StopSimulation()
	{
		_isSimulating = false;
		if (_simRoutine != null)
		{
			StopCoroutine(_simRoutine);
			_simRoutine = null;
		}
	}

	private void OnDisable()
	{
		StopSimulation();
	}

	private void OnDestroy()
	{
		StopSimulation();
	}
}
