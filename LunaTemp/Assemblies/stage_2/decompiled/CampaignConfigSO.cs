using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CampaignConfig", menuName = "Game Config/Campaign Config", order = 0)]
public class CampaignConfigSO : ScriptableObject
{
	[Header("Timelines Configuration")]
	[Tooltip("Danh sách tất cả timelines trong game")]
	public List<TimelineDataSO> Timelines = new List<TimelineDataSO>();

	[Header("Default Settings")]
	[Tooltip("Timeline mặc định khi bắt đầu game")]
	public TimelineDataSO DefaultTimeline;

	private Dictionary<int, TimelineDataSO> _timelineCacheById;

	private void OnValidate()
	{
		_timelineCacheById = null;
		for (int i = 0; i < Timelines.Count; i++)
		{
			if (Timelines[i] != null)
			{
				Timelines[i].TimelineIndex = i;
			}
		}
		if (DefaultTimeline == null && Timelines.Count > 0)
		{
			DefaultTimeline = Timelines[0];
		}
	}

	private void BuildCache()
	{
		if (_timelineCacheById != null)
		{
			return;
		}
		if (Timelines == null)
		{
			_timelineCacheById = new Dictionary<int, TimelineDataSO>();
			return;
		}
		_timelineCacheById = new Dictionary<int, TimelineDataSO>(Timelines.Count);
		foreach (TimelineDataSO timeline in Timelines)
		{
			if ((bool)timeline && !_timelineCacheById.ContainsKey(timeline.TimelineIndex))
			{
				_timelineCacheById.Add(timeline.TimelineIndex, timeline);
			}
		}
	}

	public TimelineDataSO GetTimelineById(int id)
	{
		BuildCache();
		if (_timelineCacheById == null)
		{
			return null;
		}
		_timelineCacheById.TryGetValue(id, out var timeline);
		return timeline;
	}

	public EraDataSO GetEraDataById(int timelineId, int eraId)
	{
		TimelineDataSO timeline = GetTimelineById(timelineId);
		if (!timeline)
		{
			return null;
		}
		return timeline.GetEraById(eraId);
	}

	public TimelineDataSO GetTimeline(int index)
	{
		if (index >= 0 && index < Timelines.Count)
		{
			return Timelines[index];
		}
		return null;
	}

	public int GetTotalTimelines()
	{
		return Timelines.Count;
	}

	public TimelineDataSO GetStartingTimeline()
	{
		if (DefaultTimeline != null)
		{
			return DefaultTimeline;
		}
		return (Timelines.Count > 0) ? Timelines[0] : null;
	}
}
