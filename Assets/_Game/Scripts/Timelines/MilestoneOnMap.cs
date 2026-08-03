using System.Collections;
using GamePlay.Entities;
using UnityEngine;

// [SỬA] Kế thừa PoolEntity thay vì MonoBehaviour
public class MilestoneOnMap : PoolEntity
{
    [SerializeField] private Transform mileStoneTrans;
    [SerializeField] public float duration = 0.5f;

    private Coroutine _animRoutine;
    private Transform _followTarget;
    private bool _followTargetZOnly;
    private Vector3 _followOffset;
    private Vector3 _followBasePosition;

    public void PlayAnimOpen()
    {
        if (mileStoneTrans == null)
        {
            Debug.LogError($"[{nameof(MilestoneOnMap)}] mileStoneTrans is null", this);
            return;
        }

        gameObject.SetActive(true);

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
            float k = Mathf.Clamp01(t / duration);

            float x = Mathf.Lerp(from, to, k);
            mileStoneTrans.localEulerAngles = new Vector3(x, 0f, 0f);

            yield return null;
        }

        mileStoneTrans.localEulerAngles = new Vector3(to, 0f, 0f);
        _animRoutine = null;
    }

    private void LateUpdate()
    {
        if (_followTarget == null)
        {
            return;
        }

        ApplyFollowPosition();
    }

    public void SetWorldPosition(Vector3 worldPosition)
    {
        StopFollow();
        transform.position = worldPosition;
        transform.rotation = Quaternion.identity;
    }

    public void FollowTarget(Transform target, bool zOnly, Vector3 worldOffset = default)
    {
        _followTarget = target;
        _followTargetZOnly = zOnly;
        _followOffset = worldOffset;
        _followBasePosition = transform.position;
        ApplyFollowPosition();
    }

    public void StopFollow()
    {
        _followTarget = null;
        _followTargetZOnly = false;
        _followOffset = Vector3.zero;
        _followBasePosition = transform.position;
    }

    private void ApplyFollowPosition()
    {
        if (_followTarget == null)
        {
            return;
        }

        Vector3 targetPosition = _followTarget.position + _followOffset;
        if (_followTargetZOnly)
        {
            targetPosition.x = 0f;
            targetPosition.y = 0f;
        }

        transform.position = targetPosition;
        transform.rotation = Quaternion.identity;
    }
}
