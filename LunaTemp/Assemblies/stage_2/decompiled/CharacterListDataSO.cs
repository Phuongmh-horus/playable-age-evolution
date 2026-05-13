using System;
using System.Collections.Generic;
using GamePlay.Characters;
using GamePlay.Crushers;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewCharacterList", menuName = "Game Config/Character List", order = 3)]
public class CharacterListDataSO : ScriptableObject
{
	[Serializable]
	public struct CardData
	{
		[Tooltip("Material của card")]
		public Material Material;

		[Tooltip("Sprite của card")]
		public Sprite Sprite;
	}

	[Serializable]
	public class CharacterEntry
	{
		[Tooltip("ID này tự động cập nhật theo thứ tự danh sách. Không cần sửa tay.")]
		[SerializeField]
		[HideInInspector]
		private int characterLevel;

		[Tooltip("Prefab của character")]
		public CharacterUnit CharacterPrefab;

		[Tooltip("Prefab của card")]
		public CardData CardData;

		[Tooltip("Prefab vũ khí sẽ được spawn vào tay")]
		public GameObject WeaponPrefab;

		[FormerlySerializedAs("Damage")]
		[Tooltip("Damage của unit")]
		public int UnitDamage;

		[Tooltip("Damage của vũ khí")]
		public int WeaponDamage;

		[Tooltip("Fire range của unit")]
		public int FireRange;

		public int CharacterLevel => characterLevel;

		public void SetLevel(int level)
		{
			characterLevel = level;
		}
	}

	[Tooltip("Prefab của card")]
	public CardUnit CardPrefab;

	[Header("Character List")]
	public List<CharacterEntry> Characters = new List<CharacterEntry>();

	[NonSerialized]
	private Dictionary<int, CharacterEntry> _characterLookup;

	private void OnValidate()
	{
		UpdateIds();
		NormalizeEntries();
	}

	[ContextMenu("Force Update IDs")]
	private void UpdateIds()
	{
		if (Characters != null)
		{
			for (int i = 0; i < Characters.Count; i++)
			{
				Characters[i]?.SetLevel(i + 1);
			}
		}
	}

	private void NormalizeEntries()
	{
		if (Characters == null)
		{
			return;
		}
		for (int i = 0; i < Characters.Count; i++)
		{
			CharacterEntry data = Characters[i];
			if (data != null)
			{
				data.UnitDamage = Mathf.Max(0, data.UnitDamage);
				data.WeaponDamage = Mathf.Max(0, data.WeaponDamage);
				data.FireRange = Mathf.Max(0, data.FireRange);
			}
		}
	}

	private void OnEnable()
	{
		_characterLookup = null;
	}

	public void BuildCache()
	{
		if (_characterLookup == null)
		{
			_characterLookup = new Dictionary<int, CharacterEntry>(Characters.Count);
		}
		else
		{
			_characterLookup.Clear();
		}
		for (int i = 0; i < Characters.Count; i++)
		{
			CharacterEntry data = Characters[i];
			if (data != null)
			{
				_characterLookup[data.CharacterLevel] = data;
			}
		}
	}

	public Dictionary<int, CharacterEntry> GetCharacterLookup()
	{
		if (_characterLookup == null || _characterLookup.Count == 0)
		{
			BuildCache();
		}
		return _characterLookup;
	}

	public CharacterEntry GetCharacterByLevel(int level)
	{
		if (_characterLookup == null || _characterLookup.Count == 0)
		{
			BuildCache();
		}
		if (_characterLookup.TryGetValue(level, out var data))
		{
			return data;
		}
		int maxKey = int.MinValue;
		foreach (int key in _characterLookup.Keys)
		{
			if (key > maxKey)
			{
				maxKey = key;
			}
		}
		if (maxKey != int.MinValue)
		{
			Debug.LogWarning($"Level {level} không tồn tại, sử dụng CharacterEntry của level {maxKey} (level cao nhất)");
			return _characterLookup[maxKey];
		}
		Debug.LogError($"No character data found for level {level}");
		return null;
	}
}
