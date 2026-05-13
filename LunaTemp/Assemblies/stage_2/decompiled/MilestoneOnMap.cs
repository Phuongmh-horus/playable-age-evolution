using System.Collections;
using GamePlay.Entities;
using UnityEngine;

public class MilestoneOnMap : PoolEntity
{
	[SerializeField]
	private Transform mileStoneTrans;

	[SerializeField]
	public float duration = 0.5f;

	private Coroutine _animRoutine;

	public void PlayAnimOpen()
	{
		if (mileStoneTrans == null)
		{
			Debug.LogError("[MilestoneOnMap] mileStoneTrans is null", this);
			return;
		}
		base.gameObject.SetActive(true);
		if (_animRoutine != null)
		{
			StopCoroutine(_animRoutine);
			_animRoutine = null;
		}
		_animRoutine = StartCoroutine(CoPlayOpen());
	}

	private IEnumerator CoPlayOpen()
	{
		float from = -90f;
		float to = 0f;
		float t = 0f;
		mileStoneTrans.localEulerAngles = new Vector3(from, 0f, 0f);
		if (duration <= 0f)
		{
			mileStoneTrans.localEulerAngles = new Vector3(to, 0f, 0f);
			_animRoutine = null;
			yield break;
		}
		while (t < duration)
		{
			t += Time.unscaledDeltaTime;
			float i = Mathf.Clamp01(t / duration);
			float x = Mathf.Lerp(from, to, i);
			mileStoneTrans.localEulerAngles = new Vector3(x, 0f, 0f);
			yield return null;
		}
		mileStoneTrans.localEulerAngles = new Vector3(to, 0f, 0f);
		_animRoutine = null;
	}
}
