using System.Collections.Generic;
using GamePlay.Entities;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "NewContent", menuName = "Game Config/Content", order = 4)]
public class ContentDataSO : ScriptableObject
{
	[Header("Content Information")]
	[Tooltip("ID duy nhất của content")]
	public int ContentId;

	[Tooltip("Tên content (để dễ quản lý)")]
	public string ContentName;

	[Tooltip("Mô tả content")]
	[TextArea(2, 4)]
	public string Description;

	[FormerlySerializedAs("Objects")]
	[Header("Spawnable Objects")]
	[Tooltip("Danh sách các object được sắp xếp từ đầu đến cuối map")]
	public List<SpawnableObject> SpawnableObjects = new List<SpawnableObject>();

	public List<SpawnableObject> GetObjectsByType(EntityType type)
	{
		return SpawnableObjects.FindAll((SpawnableObject obj) => obj.Prefab.EntityType == type);
	}

	public SpawnableObject GetObjectAtPosition(float position, float tolerance = 1f)
	{
		return SpawnableObjects.Find((SpawnableObject obj) => Mathf.Abs(obj.PositionOnMap - position) <= tolerance);
	}

	private void OnValidate()
	{
	}
}
