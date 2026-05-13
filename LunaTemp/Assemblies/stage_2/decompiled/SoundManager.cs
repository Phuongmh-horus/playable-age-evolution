using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;

public class SoundManager : MonoSingleton<SoundManager>
{
	[Serializable]
	private struct CachedSfxData
	{
		public AudioClip Clip;

		public float Volume;
	}

	private const string IsPlayMusicKey = "IsPlayMusic";

	private const string IsPlaySoundKey = "IsPlaySound";

	[SerializeField]
	private AudioMixer audioMixer;

	[SerializeField]
	private AudioSource bgMusicSource;

	[SerializeField]
	private AudioSource fxMusicSource;

	[SerializeField]
	private Transform fallbackAudioAnchor;

	[SerializeField]
	public SoundDataSO soundDataSO;

	[SerializeField]
	public List<AudioClip> backgroundMusics;

	[SerializeField]
	private AudioClipName[] prewarmSfxClips = new AudioClipName[2]
	{
		AudioClipName.SFX_CharacterAttack,
		AudioClipName.SFX_DropCard
	};

	private readonly Dictionary<AudioClipName, CachedSfxData> _sfxCache = new Dictionary<AudioClipName, CachedSfxData>(32);

	private bool _soundDataCacheWarmed;

	private bool _isLoopRandomBGM;

	private List<AudioClip> _backgroundMusicTemp = new List<AudioClip>();

	protected override void Awake()
	{
		base.Awake();
		GameEventBus.OnChangeSound = OnSoundChange;
		GameEventBus.OnChangeSoundFx = OnSoundFxChange;
		if (soundDataSO == null)
		{
			soundDataSO = Resources.Load<SoundDataSO>("Sound/SoundDataSO");
		}
		WarmupSoundDataCache();
		EnsureAudioSources();
	}

	private void Start()
	{
		int playMusic = PlayerPrefs.GetInt("IsPlayMusic", 1);
		int playSound = PlayerPrefs.GetInt("IsPlaySound", 1);
		OnSoundChange(playMusic);
		OnSoundFxChange(playSound);
		EnsureBgmList();
		PrewarmConfiguredSfx();
		if (bgMusicSource != null && backgroundMusics != null && backgroundMusics.Count > 0)
		{
			PlayBackGroundMusic();
		}
	}

	private void Update()
	{
		if (backgroundMusics != null && backgroundMusics.Count > 0 && _isLoopRandomBGM && !bgMusicSource.isPlaying)
		{
			AudioClip clip = RandomBGM();
			bgMusicSource.clip = clip;
			bgMusicSource.Play();
		}
	}

	public void StopBackGroundMusic()
	{
		_isLoopRandomBGM = false;
		bgMusicSource.Stop();
	}

	public void PlayBackGroundMusic()
	{
		_isLoopRandomBGM = true;
	}

	private AudioClip RandomBGM()
	{
		if (_backgroundMusicTemp.Count == 0)
		{
			_backgroundMusicTemp.AddRange(backgroundMusics);
		}
		AudioClip result = _backgroundMusicTemp[UnityEngine.Random.Range(0, _backgroundMusicTemp.Count)];
		_backgroundMusicTemp.Remove(result);
		return result;
	}

	private void EnsureBgmList()
	{
		if (backgroundMusics == null)
		{
			backgroundMusics = new List<AudioClip>();
		}
		if (backgroundMusics.Count <= 0)
		{
			AudioClip clip = Resources.Load<AudioClip>("Sound/BGM");
			if (clip != null)
			{
				backgroundMusics.Add(clip);
			}
		}
	}

	private void OnSoundChange(float currentValue)
	{
		if (!(audioMixer == null))
		{
			float maxRangeDesign = 1f;
			currentValue = Remap(currentValue, 0f, 1f, 0f, maxRangeDesign);
			float soundValue = ((currentValue == 0f) ? (-80f) : (Mathf.Log10(currentValue) * 20f));
			string parameterName = Enum.GetName(typeof(SoundMixerGroup), SoundMixerGroup.BGMusic);
			audioMixer.SetFloat(parameterName, soundValue);
		}
	}

	private void OnSoundFxChange(float currentValue)
	{
		if (!(audioMixer == null))
		{
			currentValue *= 2f;
			float soundValue = ((currentValue == 0f) ? (-80f) : (Mathf.Log10(currentValue) * 20f));
			string parameterName = Enum.GetName(typeof(SoundMixerGroup), SoundMixerGroup.SoundFx);
			audioMixer.SetFloat(parameterName, soundValue);
		}
	}

	public void PlayOneShot(AudioClip clip, float volume = 1f)
	{
		if (!(clip == null))
		{
			if (fxMusicSource == null)
			{
				EnsureAudioSources();
			}
			if (fxMusicSource == null)
			{
				AudioSource.PlayClipAtPoint(clip, GetFallbackAudioPosition(), volume);
			}
			else
			{
				fxMusicSource.PlayOneShot(clip, volume);
			}
		}
	}

	public void PlayOneShot(AudioClipName clipName)
	{
		if (clipName != 0 && TryResolveSfx(clipName, out var clipToPlay, out var volume))
		{
			PlayOneShot(clipToPlay, volume);
		}
	}

	public void StopOneShot()
	{
		if (!(fxMusicSource == null))
		{
			fxMusicSource.Stop();
		}
	}

	private void EnsureAudioSources()
	{
		if (bgMusicSource == null)
		{
			bgMusicSource = base.gameObject.AddComponent<AudioSource>();
			bgMusicSource.playOnAwake = false;
			bgMusicSource.loop = false;
			bgMusicSource.spatialBlend = 0f;
		}
		if (fxMusicSource == null)
		{
			fxMusicSource = base.gameObject.AddComponent<AudioSource>();
			fxMusicSource.playOnAwake = false;
			fxMusicSource.loop = false;
			fxMusicSource.spatialBlend = 0f;
		}
	}

	private void WarmupSoundDataCache()
	{
		if (!_soundDataCacheWarmed)
		{
			_soundDataCacheWarmed = true;
			if (!(soundDataSO == null))
			{
				soundDataSO.RebuildCache();
			}
		}
	}

	private void PrewarmConfiguredSfx()
	{
		if (prewarmSfxClips == null || prewarmSfxClips.Length == 0)
		{
			return;
		}
		for (int i = 0; i < prewarmSfxClips.Length; i++)
		{
			AudioClipName clipName = prewarmSfxClips[i];
			if (clipName != 0)
			{
				TryResolveSfx(clipName, out var _, out var _);
			}
		}
	}

	private bool TryResolveSfx(AudioClipName clipName, out AudioClip clipToPlay, out float volume)
	{
		if (_sfxCache.TryGetValue(clipName, out var cached) && cached.Clip != null)
		{
			clipToPlay = cached.Clip;
			volume = cached.Volume;
			return true;
		}
		clipToPlay = null;
		volume = 1f;
		if (soundDataSO == null)
		{
			soundDataSO = Resources.Load<SoundDataSO>("Sound/SoundDataSO");
		}
		WarmupSoundDataCache();
		if (soundDataSO != null)
		{
			SoundData soundData = soundDataSO.GetSoundData(clipName);
			if (soundData != null && soundData.Clip != null)
			{
				clipToPlay = soundData.Clip;
				volume = soundData.VolumeDefault;
			}
		}
		if (clipToPlay == null)
		{
			string clipPath = "Sound/" + clipName;
			clipToPlay = Resources.Load<AudioClip>(clipPath);
		}
		if (clipToPlay == null)
		{
			return false;
		}
		_sfxCache[clipName] = new CachedSfxData
		{
			Clip = clipToPlay,
			Volume = volume
		};
		return true;
	}

	private Vector3 GetFallbackAudioPosition()
	{
		if (fallbackAudioAnchor != null)
		{
			return fallbackAudioAnchor.position;
		}
		if (CameraFollow.Instance != null)
		{
			Camera cam = CameraFollow.Instance.GetCamera();
			if (cam != null)
			{
				return cam.transform.position;
			}
		}
		if (CameraManager.Instance != null)
		{
			CameraFollow follow = CameraManager.Instance.GetCameraFollow();
			if (follow != null)
			{
				Camera cam2 = follow.GetCamera();
				if (cam2 != null)
				{
					return cam2.transform.position;
				}
			}
		}
		return Vector3.zero;
	}

	private static float Remap(float value, float fromMin, float fromMax, float toMin, float toMax)
	{
		float t = Mathf.InverseLerp(fromMin, fromMax, value);
		return Mathf.Lerp(toMin, toMax, t);
	}
}
