using System;
using System.Collections;
using System.Collections.Generic;
using GamePlay.CollisionSystems;
using GamePlay.CombatSystems;
using GamePlay.ComponentSystems;
using GamePlay.Entities;
using GamePlay.OscillationSystems;
using TMPro;
using UnityEngine;

namespace GamePlay.Items
{
	public class StatModifierGate : StatModifierItem<StatModifierGateData>
	{
		private static readonly int FillAmountProp = Shader.PropertyToID("_FillAmount");

		[Header("Display Settings")]
		[SerializeField]
		protected TextMeshPro valueText;

		[SerializeField]
		private HitComponent hitComponent;

		[Header("Color Settings")]
		[SerializeField]
		protected MeshRenderer gateRenderer;

		[SerializeField]
		protected Color increaseColor = Color.cyan;

		[SerializeField]
		protected Color decreaseColor = Color.red;

		private MaterialPropertyBlock _propBlock;

		private MaterialPropertyBlock _textDepthMpb;

		private MaterialPropertyBlock _progressMpb;

		[Header("Armor Visual Settings")]
		[SerializeField]
		protected Transform armorParent;

		[SerializeField]
		protected float groundYOffset = 0f;

		[SerializeField]
		protected SpriteRenderer progressSprite;

		[SerializeField]
		private GameObject hpBar;

		[Header("Drop Physics Config")]
		[SerializeField]
		protected float throwForce = 3f;

		[SerializeField]
		protected float throwHeight = 2f;

		[SerializeField]
		protected float throwDuration = 0.5f;

		[Header("Bounce Config")]
		[SerializeField]
		protected float bounceHeight = 0.5f;

		[SerializeField]
		protected float bounceDuration = 0.3f;

		[Header("Sound Effects")]
		[SerializeField]
		private AudioClipName hitByWheelSound = AudioClipName.None;

		[Header("Hit Scale Pulse")]
		[SerializeField]
		private float scaleUp = 1.08f;

		[SerializeField]
		private float scaleUpDuration = 0.08f;

		[SerializeField]
		private float scaleDownDuration = 0.15f;

		[Header("Hit Bend")]
		[SerializeField]
		private float bendAngle = 12f;

		[SerializeField]
		private float bendDuration = 0.08f;

		[SerializeField]
		private float returnDuration = 0.15f;

		[Header("Oscillation")]
		[SerializeField]
		private bool onlyCenterOscillates = true;

		[SerializeField]
		private float centerXThreshold = 0.1f;

		private readonly List<Transform> _armorParts = new List<Transform>();

		private int _maxArmor;

		private int _currentActiveParts;

		private float _armorPerPart = 1f;

		private Vector3 _originalScale;

		private Quaternion _baseRotation;

		private Coroutine _scalePulseRoutine;

		private Coroutine _bendRoutine;

		private TMP_Text[] _cachedTexts;

		protected new void Awake()
		{
			SetupArmorParts();
			_textDepthMpb = new MaterialPropertyBlock();
			_progressMpb = new MaterialPropertyBlock();
			if (_entityType == EntityType.None)
			{
				_entityType = EntityType.PowerGate;
			}
		}

		private void SetupArmorParts()
		{
			_armorParts.Clear();
			if (armorParent == null)
			{
				return;
			}
			foreach (Transform child in armorParent)
			{
				_armorParts.Add(child);
			}
		}

		public override void Initialize()
		{
			base.Initialize();
			_originalScale = base.transform.localScale;
			_baseRotation = base.transform.localRotation;
			HitComponent hitComp = hitComponent;
			if (hitComp != null)
			{
				hitComp.Initialize();
				if (Pack.Hitable == null || Pack.Hitable != hitComp)
				{
					if (Pack.Hitable != null)
					{
						RegisterEvents(false);
						CollisionSystem.Unregister(Pack.Hitable);
					}
					Pack.Hitable = hitComp;
					ActiveFlags |= CapabilityFlags.Hit;
					CollisionSystem.Register(hitComp, hitComp.transform);
					RegisterEvents(true);
				}
			}
			else
			{
				Debug.LogWarning("[StatModifierGate] Missing HitComponent on " + base.name + ". Assign in Inspector.");
			}
			UpdateGateColor();
			UpdateArmor();
			UpdateText();
			UpdateImage();
			DisableOscillationIfSide();
			StartCoroutine(FixTextDepthDelayed());
		}

		private IEnumerator FixTextDepthDelayed()
		{
			yield return null;
			CacheTextsIfNeeded();
			if (_cachedTexts == null || _cachedTexts.Length == 0)
			{
				yield break;
			}
			TMP_Text[] cachedTexts = _cachedTexts;
			foreach (TMP_Text t in cachedTexts)
			{
				if (!(t == null))
				{
					t.ForceMeshUpdate();
					ApplyDepthToSingleText(t);
				}
			}
		}

		private void ApplyDepthToSingleText(TMP_Text t)
		{
			if (t == null)
			{
				return;
			}
			t.isOverlay = true;
			Renderer renderer = t.GetComponent<Renderer>();
			if (!(renderer == null))
			{
				if (_textDepthMpb == null)
				{
					_textDepthMpb = new MaterialPropertyBlock();
				}
				renderer.GetPropertyBlock(_textDepthMpb);
				_textDepthMpb.SetInt("_ZTest", 8);
				renderer.SetPropertyBlock(_textDepthMpb);
				renderer.sortingOrder = 1000;
				Material shared = renderer.sharedMaterial;
				if (shared != null && shared.renderQueue != 4000)
				{
					shared.renderQueue = 4000;
				}
			}
		}

		private void DisableOscillationIfSide()
		{
			StartCoroutine(CoDisableOscillationDelayed());
		}

		private IEnumerator CoDisableOscillationDelayed()
		{
			if (!onlyCenterOscillates)
			{
				yield break;
			}
			yield return null;
			if ((ActiveFlags & CapabilityFlags.Oscillate) != 0 && Pack.Oscillator != null)
			{
				float worldX = base.Transform.position.x;
				if (!(Mathf.Abs(worldX) <= 0.5f))
				{
					OscillationSystem.Unregister(Pack.Oscillator);
				}
			}
		}

		protected override void AdjustStatModifierValue(int value = 0)
		{
			int previousArmor = Data.Armor;
			base.AdjustStatModifierValue(value);
			if (Data.Armor != previousArmor && _armorParts.Count > 0)
			{
				HandleArmorVisuals();
			}
			UpdateGateColor();
			UpdateText();
			UpdateImage();
		}

		protected override void HandleWheelCollision()
		{
			base.HandleWheelCollision();
			PlayScalePulse();
			if (MonoSingleton<SoundManager>.Instance != null)
			{
				MonoSingleton<SoundManager>.Instance.PlayOneShot(hitByWheelSound);
			}
		}

		protected override void HandleNonWheelCollision(IAttacker source)
		{
			base.HandleNonWheelCollision(source);
			PlayBend();
		}

		private void PlayScalePulse()
		{
			if (base.isActiveAndEnabled)
			{
				if (_scalePulseRoutine != null)
				{
					StopCoroutine(_scalePulseRoutine);
				}
				_scalePulseRoutine = StartCoroutine(CoScalePulse());
			}
		}

		private IEnumerator CoScalePulse()
		{
			Vector3 from = _originalScale;
			Vector3 to = _originalScale * scaleUp;
			float t2 = 0f;
			while (t2 < scaleUpDuration)
			{
				t2 += Time.deltaTime;
				float i = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, scaleUpDuration));
				base.transform.localScale = Vector3.Lerp(from, to, i);
				yield return null;
			}
			t2 = 0f;
			while (t2 < scaleDownDuration)
			{
				t2 += Time.deltaTime;
				float j = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, scaleDownDuration));
				base.transform.localScale = Vector3.Lerp(to, _originalScale, j);
				yield return null;
			}
			base.transform.localScale = _originalScale;
			_scalePulseRoutine = null;
		}

		private void PlayBend()
		{
			if (base.isActiveAndEnabled)
			{
				if (_bendRoutine != null)
				{
					StopCoroutine(_bendRoutine);
				}
				_bendRoutine = StartCoroutine(CoBend());
			}
		}

		private IEnumerator CoBend()
		{
			Quaternion from = _baseRotation;
			Quaternion to = _baseRotation * Quaternion.Euler(0f - bendAngle, 0f, 0f);
			float t2 = 0f;
			while (t2 < bendDuration)
			{
				t2 += Time.deltaTime;
				float i = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, bendDuration));
				base.transform.localRotation = Quaternion.Slerp(from, to, i);
				yield return null;
			}
			t2 = 0f;
			while (t2 < returnDuration)
			{
				t2 += Time.deltaTime;
				float j = Mathf.Clamp01(t2 / Mathf.Max(0.0001f, returnDuration));
				base.transform.localRotation = Quaternion.Slerp(to, _baseRotation, j);
				yield return null;
			}
			base.transform.localRotation = _baseRotation;
			_bendRoutine = null;
		}

		private void HandleArmorVisuals()
		{
			if (_armorPerPart <= 0f)
			{
				_armorPerPart = 1f;
			}
			int neededParts = Mathf.CeilToInt((float)Data.Armor / _armorPerPart);
			neededParts = Mathf.Clamp(neededParts, 0, _armorParts.Count);
			while (_currentActiveParts > neededParts)
			{
				int partIndex = _currentActiveParts - 1;
				Transform partToDrop = _armorParts[partIndex];
				if (partToDrop != null && partToDrop.gameObject.activeSelf)
				{
					DropArmorPart(partToDrop);
				}
				_currentActiveParts--;
			}
		}

		private void DropArmorPart(Transform part)
		{
			part.SetParent(null);
			Vector3 startPos = part.position;
			Vector3 backwardDir = -base.transform.forward;
			float randomAngle = UnityEngine.Random.Range(-20f, 20f);
			Vector3 throwDir = Quaternion.Euler(0f, randomAngle, 0f) * backwardDir;
			Vector3 landPos = startPos + throwDir * throwForce;
			float targetGroundY = (landPos.y = base.transform.position.y + groundYOffset);
			Quaternion startRot = part.rotation;
			Quaternion landRot = Quaternion.Euler(-90f, UnityEngine.Random.Range(0f, 360f), 0f);
			StartCoroutine(ThrowThenBounceRoutine(part, startPos, landPos, startRot, landRot, throwDir, targetGroundY));
		}

		private IEnumerator ThrowThenBounceRoutine(Transform part, Vector3 startPos, Vector3 landPos, Quaternion startRot, Quaternion landRot, Vector3 throwDir, float groundY)
		{
			yield return Tween01(throwDuration, delegate(float t)
			{
				float x2 = Mathf.Lerp(startPos.x, landPos.x, t);
				float z2 = Mathf.Lerp(startPos.z, landPos.z, t);
				float num3 = Mathf.Lerp(startPos.y, landPos.y, t);
				float num4 = 4f * throwHeight * t * (1f - t);
				part.position = new Vector3(x2, num3 + num4, z2);
				part.rotation = Quaternion.Slerp(startRot, landRot, t);
			});
			part.rotation = landRot;
			Vector3 finalRestPos = landPos + throwDir.normalized * 0.5f;
			finalRestPos.y = groundY;
			yield return Tween01(bounceDuration, delegate(float t)
			{
				float num = EaseOutQuad(t);
				float x = Mathf.Lerp(landPos.x, finalRestPos.x, num);
				float z = Mathf.Lerp(landPos.z, finalRestPos.z, num);
				float num2 = 4f * bounceHeight * num * (1f - num);
				part.position = new Vector3(x, groundY + num2, z);
			});
		}

		private void UpdateGateColor()
		{
			if (!(gateRenderer == null))
			{
				if (_propBlock == null)
				{
					_propBlock = new MaterialPropertyBlock();
				}
				gateRenderer.GetPropertyBlock(_propBlock);
				Color targetColor = ((Data.Value > 0) ? increaseColor : decreaseColor);
				_propBlock.SetColor("_Color", targetColor);
				gateRenderer.SetPropertyBlock(_propBlock);
			}
		}

		private void UpdateArmor()
		{
			if (Data.Armor <= 0)
			{
				foreach (Transform part in _armorParts)
				{
					if (part != null)
					{
						part.gameObject.SetActive(false);
					}
				}
				_maxArmor = 0;
				_currentActiveParts = 0;
				_armorPerPart = 1f;
				return;
			}
			foreach (Transform part2 in _armorParts)
			{
				if (part2 != null)
				{
					part2.gameObject.SetActive(true);
				}
			}
			_maxArmor = Data.Armor;
			_currentActiveParts = _armorParts.Count;
			_armorPerPart = ((_armorParts.Count > 0) ? ((float)_maxArmor / (float)_armorParts.Count) : 1f);
			if (_armorPerPart <= 0f)
			{
				_armorPerPart = 1f;
			}
		}

		private void UpdateText()
		{
			if (valueText != null)
			{
				valueText.text = Data.Value.ToString();
			}
			ApplyDepthToAllTexts();
		}

		private void CacheTextsIfNeeded()
		{
			if (_cachedTexts == null || _cachedTexts.Length == 0)
			{
				_cachedTexts = GetComponentsInChildren<TMP_Text>(true);
			}
		}

		private void ApplyDepthToAllTexts()
		{
			CacheTextsIfNeeded();
			if (_cachedTexts == null || _cachedTexts.Length == 0)
			{
				return;
			}
			for (int i = 0; i < _cachedTexts.Length; i++)
			{
				TMP_Text t = _cachedTexts[i];
				if (!(t == null))
				{
					ApplyDepthToSingleText(t);
				}
			}
		}

		private void UpdateImage()
		{
			if (progressSprite == null)
			{
				return;
			}
			if (Data.Armor <= 0)
			{
				if (hpBar != null)
				{
					hpBar.SetActive(false);
				}
				return;
			}
			if (hpBar != null)
			{
				hpBar.SetActive(true);
			}
			float armorPercent = ((_maxArmor > 0) ? ((float)Data.Armor / (float)_maxArmor) : 0f);
			float min = 0.532f;
			float max = 0.792f;
			float fillAmount = Mathf.Lerp(min, max, armorPercent);
			if (_progressMpb == null)
			{
				_progressMpb = new MaterialPropertyBlock();
			}
			progressSprite.GetPropertyBlock(_progressMpb);
			_progressMpb.SetFloat(FillAmountProp, fillAmount);
			progressSprite.SetPropertyBlock(_progressMpb);
		}

		private static IEnumerator Tween01(float duration, Action<float> onUpdate)
		{
			if (duration <= 0f)
			{
				onUpdate?.Invoke(1f);
				yield break;
			}
			float t = 0f;
			while (t < duration)
			{
				t += Time.deltaTime;
				float v = Mathf.Clamp01(t / duration);
				onUpdate?.Invoke(v);
				yield return null;
			}
			onUpdate?.Invoke(1f);
		}

		private static float EaseOutQuad(float t)
		{
			return 1f - (1f - t) * (1f - t);
		}

		private static Transform FindChildContains(Transform root, string contains)
		{
			if (root == null)
			{
				return null;
			}
			Queue<Transform> q = new Queue<Transform>();
			q.Enqueue(root);
			while (q.Count > 0)
			{
				Transform cur = q.Dequeue();
				if (cur.name.Contains(contains))
				{
					return cur;
				}
				for (int i = 0; i < cur.childCount; i++)
				{
					q.Enqueue(cur.GetChild(i));
				}
			}
			return null;
		}
	}
}
