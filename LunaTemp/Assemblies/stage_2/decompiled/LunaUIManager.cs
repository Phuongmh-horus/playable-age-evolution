using System;
using System.Collections;
using System.Collections.Generic;
using Luna.Unity;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LunaUIManager : MonoBehaviour
{
	[Header("Tutorial Layer")]
	[SerializeField]
	private GameObject tutorialLayer;

	[SerializeField]
	private RectTransform tutorialHand;

	[SerializeField]
	private RectTransform tutorialHandTrack;

	[SerializeField]
	private TMP_Text tutorialTMPText;

	[FormerlySerializedAs("tutorialText")]
	[SerializeField]
	private Text tutorialTextLegacy;

	[SerializeField]
	private float handMoveDistance = 200f;

	[SerializeField]
	private float handMoveDuration = 1.2f;

	[SerializeField]
	private Vector2 handOffset = Vector2.zero;

	[SerializeField]
	private float textScaleUp = 1.08f;

	[SerializeField]
	private float textScaleDuration = 0.7f;

	[Header("Endcard")]
	[SerializeField]
	private GameObject endcardRoot;

	[SerializeField]
	private GameObject endcardSingle;

	[SerializeField]
	private float endcardDelay = 0.5f;

	[SerializeField]
	private float endcardFadeDuration = 0.4f;

	[SerializeField]
	private CanvasGroup endcardCanvasGroup;

	[Header("CTA Buttons")]
	[SerializeField]
	private List<Button> ctaButtons = new List<Button>();

	[SerializeField]
	private float buttonPulseScale = 1.08f;

	[SerializeField]
	private float buttonPulseDuration = 0.6f;

	[SerializeField]
	private float ctaOnlyPulseScale = 1.1f;

	[SerializeField]
	private float ctaOnlyStartScale = 0.9f;

	[SerializeField]
	private float ctaImpactStartScale = 1.7f;

	[SerializeField]
	private float ctaImpactStartAngle = -18f;

	[SerializeField]
	private float ctaImpactDuration = 0.18f;

	[Header("Behavior")]
	[SerializeField]
	private bool pauseOnTutorial = true;

	[SerializeField]
	private bool pauseOnEndcard = true;

	[SerializeField]
	private bool pauseTimeScaleOnEndcard = false;

	[SerializeField]
	private bool autoOpenStoreOnEndcard = true;

	private Vector2 _handBaseAnchoredPos;

	private Coroutine _handRoutine;

	private Coroutine _buttonPulseRoutine;

	private Coroutine _textRoutine;

	private Vector3 _textBaseScale = Vector3.one;

	private bool _endGameSent;

	private Coroutine _endcardRoutine;

	private bool _useCtaOnlyPulse;

	private bool _tutorialPauseApplied;

	public static LunaUIManager Instance { get; private set; }

	public bool IsTutorialVisible => tutorialLayer != null && tutorialLayer.activeSelf;

	private void OnEnable()
	{
		GameEventBus.OnGameEnd = (Action<bool>)Delegate.Combine(GameEventBus.OnGameEnd, new Action<bool>(HandleGameEnd));
		GameEventBus.OnShowCTA = (Action)Delegate.Combine(GameEventBus.OnShowCTA, new Action(HandleShowCTA));
	}

	private void OnDisable()
	{
		GameEventBus.OnGameEnd = (Action<bool>)Delegate.Remove(GameEventBus.OnGameEnd, new Action<bool>(HandleGameEnd));
		GameEventBus.OnShowCTA = (Action)Delegate.Remove(GameEventBus.OnShowCTA, new Action(HandleShowCTA));
	}

	private void Awake()
	{
		if (Instance != null && Instance != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		Instance = this;
		ResolveTutorialTextReference();
	}

	private void OnDestroy()
	{
		if (Instance == this)
		{
			Instance = null;
		}
	}

	private void Start()
	{
		ResolveTutorialTextReference();
		EnsureEventSystem();
		if (tutorialLayer != null)
		{
			ShowTutorial(true);
		}
		if (endcardRoot != null)
		{
			endcardRoot.SetActive(false);
		}
		SetCTAButtonsVisible(false);
		EnsureEndcardCanvasGroup();
		WireCTAButtons();
		if (tutorialHand != null)
		{
			_handBaseAnchoredPos = tutorialHand.anchoredPosition;
		}
		if (tutorialTMPText != null)
		{
			_textBaseScale = tutorialTMPText.rectTransform.localScale;
		}
	}

	private void Update()
	{
		if (tutorialLayer != null && tutorialLayer.activeSelf)
		{
			if (pauseOnTutorial && !_tutorialPauseApplied)
			{
				ForcePauseGame();
				_tutorialPauseApplied = true;
			}
			if (Input.GetMouseButtonDown(0) || Input.touchCount > 0)
			{
				StartGameplayFromTutorial();
			}
		}
	}

	private void ShowTutorial(bool show)
	{
		if (tutorialLayer != null)
		{
			tutorialLayer.SetActive(show);
		}
		if (show)
		{
			_tutorialPauseApplied = false;
		}
		if (show)
		{
			StartHandAnimation();
			StartTextPulse();
		}
		else
		{
			StopHandAnimation();
			StopTextPulse();
		}
	}

	private void StartGameplayFromTutorial()
	{
		ShowTutorial(false);
		if (MonoSingleton<GameplayManager>.Instance != null)
		{
			GameplayManager.IsGameStarted = true;
			MonoSingleton<GameplayManager>.Instance.ContinueGame();
		}
		GameEventBus.OnGameStart?.Invoke();
	}

	private void HandleGameEnd(bool isWin)
	{
		ShowEndcard();
	}

	private void HandleShowCTA()
	{
		SetCTAButtonsVisible(true);
	}

	public void ShowCtaOnlyEndgame()
	{
		EnsureEventSystem();
		if (tutorialLayer != null)
		{
			tutorialLayer.SetActive(false);
		}
		if (endcardRoot != null)
		{
			endcardRoot.SetActive(false);
		}
		_useCtaOnlyPulse = true;
		SetCTAButtonsVisible(true);
	}

	private void ShowEndcard()
	{
		ShowTutorial(false);
		EnsureEventSystem();
		if (_endcardRoutine != null)
		{
			StopCoroutine(_endcardRoutine);
		}
		_endcardRoutine = StartCoroutine(EndcardRoutine());
	}

	private IEnumerator EndcardRoutine()
	{
		float delay = Mathf.Max(0f, endcardDelay);
		if (delay > 0f)
		{
			yield return new WaitForSeconds(delay);
		}
		EnsureEndcardCanvasGroup();
		if (endcardRoot != null)
		{
			endcardRoot.SetActive(true);
		}
		if (endcardSingle != null)
		{
			endcardSingle.SetActive(true);
		}
		if (endcardCanvasGroup != null)
		{
			endcardCanvasGroup.alpha = 0f;
			endcardCanvasGroup.interactable = false;
			endcardCanvasGroup.blocksRaycasts = false;
		}
		SetCTAButtonsVisible(true);
		yield return FadeInEndcard();
		if (endcardCanvasGroup != null)
		{
			endcardCanvasGroup.interactable = true;
			endcardCanvasGroup.blocksRaycasts = true;
		}
		SendEndGameIfNeeded();
		if (autoOpenStoreOnEndcard)
		{
			OpenStoreNow();
		}
		if (pauseOnEndcard)
		{
			ForcePauseGame();
			if (pauseTimeScaleOnEndcard)
			{
				Time.timeScale = 0f;
			}
		}
		_endcardRoutine = null;
	}

	private void EnsureEndcardCanvasGroup()
	{
		if (!(endcardCanvasGroup != null) && !(endcardRoot == null))
		{
			endcardCanvasGroup = endcardRoot.GetComponent<CanvasGroup>();
			if (endcardCanvasGroup == null)
			{
				endcardCanvasGroup = endcardRoot.AddComponent<CanvasGroup>();
			}
		}
	}

	private IEnumerator FadeInEndcard()
	{
		if (!(endcardCanvasGroup == null))
		{
			float duration = Mathf.Max(0.05f, endcardFadeDuration);
			float t = 0f;
			while (t < duration)
			{
				t += Time.unscaledDeltaTime;
				float i = Mathf.Clamp01(t / duration);
				endcardCanvasGroup.alpha = i;
				yield return null;
			}
			endcardCanvasGroup.alpha = 1f;
		}
	}

	private void SetCTAButtonsVisible(bool visible)
	{
		if (ctaButtons == null)
		{
			return;
		}
		for (int j = 0; j < ctaButtons.Count; j++)
		{
			if (ctaButtons[j] != null)
			{
				ctaButtons[j].gameObject.SetActive(visible);
				ctaButtons[j].interactable = visible;
				Graphic graphic = ctaButtons[j].targetGraphic;
				if (graphic != null)
				{
					graphic.raycastTarget = true;
				}
			}
		}
		if (visible)
		{
			WireCTAButtons();
			if (_useCtaOnlyPulse)
			{
				for (int i = 0; i < ctaButtons.Count; i++)
				{
					Button btn = ctaButtons[i];
					if (!(btn == null))
					{
						btn.transform.localScale = new Vector3(ctaOnlyStartScale, ctaOnlyStartScale, ctaOnlyStartScale);
					}
				}
			}
			StartButtonPulse();
		}
		else
		{
			StopButtonPulse();
		}
	}

	public void OnCTAClicked()
	{
		GameEventBus.OnCTAClicked?.Invoke();
		OpenStoreNow();
	}

	private void ForcePauseGame()
	{
		if (!(MonoSingleton<GameplayManager>.Instance == null))
		{
			if (GameplayManager.IsGameStarted)
			{
				GameplayManager.IsGameStarted = false;
			}
			MonoSingleton<GameplayManager>.Instance.PauseGame();
		}
	}

	private void SendEndGameIfNeeded()
	{
		if (!_endGameSent)
		{
			_endGameSent = true;
			LifeCycle.GameEnded();
		}
	}

	private void OpenStoreNow()
	{
		SendEndGameIfNeeded();
		Playable.InstallFullGame();
	}

	private void StartHandAnimation()
	{
		if (!(tutorialHand == null))
		{
			if (_handRoutine != null)
			{
				StopCoroutine(_handRoutine);
			}
			_handRoutine = StartCoroutine(HandMoveRoutine());
		}
	}

	private void StopHandAnimation()
	{
		if (_handRoutine != null)
		{
			StopCoroutine(_handRoutine);
			_handRoutine = null;
		}
		if (tutorialHand != null)
		{
			tutorialHand.anchoredPosition = _handBaseAnchoredPos;
		}
	}

	private void StartTextPulse()
	{
		if (!(tutorialTMPText == null))
		{
			if (_textRoutine != null)
			{
				StopCoroutine(_textRoutine);
			}
			_textRoutine = StartCoroutine(TextPulseRoutine());
		}
	}

	private void StopTextPulse()
	{
		if (_textRoutine != null)
		{
			StopCoroutine(_textRoutine);
			_textRoutine = null;
		}
		if (tutorialTMPText != null)
		{
			tutorialTMPText.rectTransform.localScale = _textBaseScale;
		}
	}

	private void StartButtonPulse()
	{
		if (_buttonPulseRoutine != null)
		{
			StopCoroutine(_buttonPulseRoutine);
		}
		_buttonPulseRoutine = StartCoroutine(ButtonImpactThenPulseRoutine());
	}

	private void StopButtonPulse()
	{
		if (_buttonPulseRoutine != null)
		{
			StopCoroutine(_buttonPulseRoutine);
			_buttonPulseRoutine = null;
		}
		if (ctaButtons == null)
		{
			return;
		}
		for (int i = 0; i < ctaButtons.Count; i++)
		{
			if (ctaButtons[i] != null)
			{
				ctaButtons[i].transform.localScale = Vector3.one;
			}
		}
	}

	private IEnumerator ButtonImpactThenPulseRoutine()
	{
		float impactDuration = Mathf.Max(0.05f, ctaImpactDuration);
		float impactT = 0f;
		while (impactT < impactDuration)
		{
			impactT += Time.unscaledDeltaTime;
			float l = Mathf.Clamp01(impactT / impactDuration);
			float scale = Mathf.Lerp(ctaImpactStartScale, 1f, l);
			float angle = Mathf.Lerp(ctaImpactStartAngle, 0f, l);
			for (int i = 0; i < ctaButtons.Count; i++)
			{
				Button btn = ctaButtons[i];
				if (!(btn == null) && btn.gameObject.activeInHierarchy)
				{
					RectTransform rt = btn.transform as RectTransform;
					if (rt != null)
					{
						rt.localScale = new Vector3(scale, scale, scale);
						rt.localRotation = Quaternion.Euler(0f, 0f, angle);
					}
					else
					{
						btn.transform.localScale = new Vector3(scale, scale, scale);
						btn.transform.localRotation = Quaternion.Euler(0f, 0f, angle);
					}
				}
			}
			yield return null;
		}
		for (int j = 0; j < ctaButtons.Count; j++)
		{
			Button btn2 = ctaButtons[j];
			if (!(btn2 == null))
			{
				btn2.transform.localRotation = Quaternion.identity;
			}
		}
		float duration = Mathf.Max(0.05f, buttonPulseDuration);
		while (ctaButtons != null && ctaButtons.Count > 0)
		{
			float t = Mathf.PingPong(Time.unscaledTime / duration, 1f);
			float scale2;
			if (_useCtaOnlyPulse)
			{
				scale2 = Mathf.Lerp(ctaOnlyStartScale, ctaOnlyPulseScale, t);
			}
			else
			{
				float targetScale = buttonPulseScale;
				scale2 = Mathf.Lerp(1f, targetScale, t);
			}
			for (int k = 0; k < ctaButtons.Count; k++)
			{
				Button btn3 = ctaButtons[k];
				if (!(btn3 == null) && btn3.gameObject.activeInHierarchy)
				{
					btn3.transform.localScale = new Vector3(scale2, scale2, scale2);
				}
			}
			yield return null;
		}
		_buttonPulseRoutine = null;
	}

	private void WireCTAButtons()
	{
		if (ctaButtons == null)
		{
			return;
		}
		for (int i = 0; i < ctaButtons.Count; i++)
		{
			Button btn = ctaButtons[i];
			if (!(btn == null))
			{
				btn.onClick.RemoveListener(OnCTAClicked);
				btn.onClick.AddListener(OnCTAClicked);
			}
		}
	}

	private void EnsureEventSystem()
	{
		if (!(EventSystem.current != null))
		{
			GameObject go = new GameObject("EventSystem");
			go.AddComponent<EventSystem>();
			go.AddComponent<StandaloneInputModule>();
		}
	}

	private void ResolveTutorialTextReference()
	{
		if (tutorialTMPText != null)
		{
			return;
		}
		if (tutorialTextLegacy != null)
		{
			tutorialTMPText = tutorialTextLegacy.GetComponent<TMP_Text>();
			if (tutorialTMPText == null)
			{
				tutorialTMPText = tutorialTextLegacy.GetComponentInChildren<TMP_Text>(true);
			}
			if (tutorialTMPText == null)
			{
				tutorialTMPText = ConvertLegacyTextToTmp(tutorialTextLegacy);
			}
		}
		if (tutorialTMPText == null && tutorialLayer != null)
		{
			tutorialTMPText = tutorialLayer.GetComponentInChildren<TMP_Text>(true);
		}
	}

	private static TMP_Text ConvertLegacyTextToTmp(Text legacyText)
	{
		if (legacyText == null)
		{
			return null;
		}
		TextMeshProUGUI tmp = legacyText.GetComponent<TextMeshProUGUI>();
		if (tmp == null)
		{
			tmp = legacyText.gameObject.AddComponent<TextMeshProUGUI>();
		}
		tmp.text = legacyText.text;
		tmp.fontSize = legacyText.fontSize;
		tmp.color = legacyText.color;
		tmp.raycastTarget = legacyText.raycastTarget;
		tmp.alignment = ConvertAlignment(legacyText.alignment);
		if (tmp.font == null && TMP_Settings.defaultFontAsset != null)
		{
			tmp.font = TMP_Settings.defaultFontAsset;
		}
		legacyText.enabled = false;
		return tmp;
	}

	private static TextAlignmentOptions ConvertAlignment(TextAnchor anchor)
	{
		switch (anchor)
		{
		case TextAnchor.UpperLeft:
			return TextAlignmentOptions.TopLeft;
		case TextAnchor.UpperCenter:
			return TextAlignmentOptions.Top;
		case TextAnchor.UpperRight:
			return TextAlignmentOptions.TopRight;
		case TextAnchor.MiddleLeft:
			return TextAlignmentOptions.Left;
		case TextAnchor.MiddleCenter:
			return TextAlignmentOptions.Center;
		case TextAnchor.MiddleRight:
			return TextAlignmentOptions.Right;
		case TextAnchor.LowerLeft:
			return TextAlignmentOptions.BottomLeft;
		case TextAnchor.LowerCenter:
			return TextAlignmentOptions.Bottom;
		case TextAnchor.LowerRight:
			return TextAlignmentOptions.BottomRight;
		default:
			return TextAlignmentOptions.Center;
		}
	}

	private IEnumerator TextPulseRoutine()
	{
		if (!(tutorialTMPText == null))
		{
			RectTransform rect = tutorialTMPText.rectTransform;
			Vector3 from = _textBaseScale;
			Vector3 to = _textBaseScale * textScaleUp;
			float duration = Mathf.Max(0.05f, textScaleDuration);
			while (tutorialLayer != null && tutorialLayer.activeSelf)
			{
				float t = Mathf.PingPong(Time.unscaledTime / duration, 1f);
				rect.localScale = Vector3.Lerp(from, to, t);
				yield return null;
			}
			rect.localScale = _textBaseScale;
			_textRoutine = null;
		}
	}

	private IEnumerator HandMoveRoutine()
	{
		if (!(tutorialHand == null))
		{
			Vector2 basePos = GetTrackAnchoredPosition() + handOffset;
			float duration = Mathf.Max(0.1f, handMoveDuration);
			while (tutorialLayer != null && tutorialLayer.activeSelf)
			{
				float t = Mathf.PingPong(Time.unscaledTime / duration, 1f);
				float x = Mathf.Lerp(0f - handMoveDistance, handMoveDistance, t);
				tutorialHand.anchoredPosition = basePos + new Vector2(x, 0f);
				yield return null;
			}
			tutorialHand.anchoredPosition = basePos;
			_handRoutine = null;
		}
	}

	private Vector2 GetTrackAnchoredPosition()
	{
		if (tutorialHand == null)
		{
			return Vector2.zero;
		}
		if (tutorialHandTrack == null)
		{
			return _handBaseAnchoredPos;
		}
		RectTransform parentRect = tutorialHand.parent as RectTransform;
		if (parentRect == null)
		{
			return tutorialHandTrack.anchoredPosition;
		}
		Canvas canvas = tutorialHand.GetComponentInParent<Canvas>();
		Camera cam = null;
		if (canvas != null && canvas.renderMode != 0)
		{
			cam = canvas.worldCamera;
			if (cam == null && CameraFollow.Instance != null)
			{
				cam = CameraFollow.Instance.GetCamera();
			}
			if (cam == null && CameraManager.Instance != null)
			{
				CameraFollow follow = CameraManager.Instance.GetCameraFollow();
				if (follow != null)
				{
					cam = follow.GetCamera();
				}
			}
		}
		Vector2 screenPos = RectTransformUtility.WorldToScreenPoint(cam, tutorialHandTrack.position);
		if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, screenPos, cam, out var localPos))
		{
			return localPos;
		}
		return tutorialHandTrack.anchoredPosition;
	}
}
