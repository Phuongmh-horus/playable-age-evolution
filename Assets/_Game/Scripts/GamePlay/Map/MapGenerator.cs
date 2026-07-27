using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using GamePlay.Roads;

namespace GamePlay.Map
{
    public class MapGenerator : MonoBehaviour
    {
        private enum ForwardAxis
        {
            X,
            Z
        }

        [Header("Data")]
        [SerializeField] private MapDataSO mapData;

        [SerializeField] private Transform backGroundParent;
        [SerializeField] private bool clearAllBackgroundChildren = true;
        [Header("Runtime BG Culling")]
        [SerializeField] private bool enablePassedBackgroundCulling = true;
        [SerializeField, Min(0.02f)] private float cullCheckInterval = 0.08f;
        [SerializeField, Min(0f)] private float cullDistanceBehindWheel = 3f;
        [SerializeField, Min(0f)] private float cullDistanceAheadWheel = 680f;
        [SerializeField, Min(0f)] private float startupCullDistanceAheadWheel = 220f;
        [SerializeField, Min(0f)] private float cullVisibilityPadding = 30f;
        [SerializeField, Min(0.01f)] private float cullUpdateMoveThreshold = 0.15f;
        [SerializeField] private ForwardAxis mapForwardAxis = ForwardAxis.Z;
        [SerializeField] private bool forwardAxisPositive = true;
        [SerializeField] private float finishLengthDelay = 15f;
        [SerializeField] private float segmentGap = 45f; // Gap between segments for gates
        [SerializeField] private bool disableWholeBackgroundChunk = true;

        public List<RoadSegment> activeSegments = new List<RoadSegment>();
        private Transform lastExitPoint;

        private GameObject _backGroundGO;
        private Transform _wheelTransform;
        private Coroutine _backgroundCullRoutine;
        private WaitForSeconds _cullWait;
        private readonly List<BackgroundChunk> _backgroundChunks = new List<BackgroundChunk>();
        private float _lastWheelForwardForCulling = float.NaN;

        private sealed class BackgroundChunk
        {
            public Transform Root;
            public Renderer[] Renderers;
            public float MinForward;
            public float MaxForward;
            public bool IsVisible;
        }

        // Public method to allow MapContentGenerator to access active segments
        public List<RoadSegment> GetActiveSegments()
        {
            return activeSegments;
        }
        //Get Position
        public Transform GetSpawnPlayerTransform()
        {
            var segments = GetActiveSegments();
            return segments[0].EntryPoint;
        }

        public void GenerateMap(MapDataSO mapDataSo, ContentDataSO contentDataSo = null, ContentDataSO towerZoneContentSo = null)
        {
            mapData = mapDataSo;
            GenerateAllSegmentsFromData(contentDataSo, towerZoneContentSo);
        }

        public MapDataSO CurrentMapData => mapData;

        public void BindWheelTransform(Transform wheelTransform)
        {
            _wheelTransform = wheelTransform;
            _lastWheelForwardForCulling = float.NaN;
            // if (_backgroundChunks.Count == 0)
            // {
            //     RebuildBackgroundChunks();
            // }
            UpdateBackgroundVisibility();
            EnsureBackgroundCullRoutine();
        }

        private void GenerateAllSegmentsFromData(ContentDataSO contentDataSo = null, ContentDataSO towerZoneContentSo = null)
        {
            ClearMap();

            if (mapData == null || mapData.RoadSegment == null)
            {
                Debug.LogWarning("MapData is not set or has no RoadSegment.");
                return;
            }

            int totalSegments = 0;
            if (contentDataSo != null && contentDataSo.Segments != null) totalSegments += contentDataSo.Segments.Count;
            if (towerZoneContentSo != null && towerZoneContentSo.Segments != null) totalSegments += towerZoneContentSo.Segments.Count;

            if (totalSegments > 0)
            {
                int currentSegment = 0;
                if (contentDataSo != null && contentDataSo.Segments != null)
                {
                    for (int i = 0; i < contentDataSo.Segments.Count; i++)
                    {
                        var segData = contentDataSo.Segments[i];
                        bool isLast = currentSegment == totalSegments - 1;
                        SpawnSegment(segData.Length, isLast ? mapData.FinishLength : 0f);
                        currentSegment++;
                    }
                }

                if (towerZoneContentSo != null && towerZoneContentSo.Segments != null)
                {
                    for (int i = 0; i < towerZoneContentSo.Segments.Count; i++)
                    {
                        var segData = towerZoneContentSo.Segments[i];
                        bool isLast = currentSegment == totalSegments - 1;
                        SpawnSegment(segData.Length, isLast ? mapData.FinishLength : 0f);
                        currentSegment++;
                    }
                }
            }
            else
            {
                SpawnSegment(mapData.ContentLength, mapData.FinishLength);
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.SceneManagement.EditorSceneManager.MarkSceneDirty(gameObject.scene);
            }
#endif

            // Background theo era/map
            if (backGroundParent != null && mapData.BackGround != null)
            {
                _backGroundGO = Instantiate(mapData.BackGround, backGroundParent);
            }

            EnsureBackgroundCullRoutine();
        }

        private void ClearMap()
        {
            // Clear children road segments
#if UNITY_EDITOR
            foreach (var seg in activeSegments)
            {
                if (seg != null) UnityEditor.Undo.DestroyObjectImmediate(seg.gameObject);
            }
#else
            foreach (var seg in activeSegments)
            {
                if (seg != null) DestroyImmediate(seg.gameObject);
            }
#endif

            if (backGroundParent != null && clearAllBackgroundChildren)
            {
                for (int i = backGroundParent.childCount - 1; i >= 0; i--)
                {
                    SafeDestroy(backGroundParent.GetChild(i).gameObject);
                }
            }
            else if (_backGroundGO != null)
            {
                SafeDestroy(_backGroundGO);
            }
            _backGroundGO = null;

            activeSegments.Clear();
            ClearBackgroundChunks();

            // Reset to self
            lastExitPoint = transform;
        }

        private void OnDisable()
        {
            StopBackgroundCullRoutine();
        }

        private void EnsureBackgroundCullRoutine()
        {
            if (!Application.isPlaying) return;
            if (!enablePassedBackgroundCulling) return;
            if (_backgroundChunks.Count == 0) return;
            if (_backgroundCullRoutine != null) return;

            _cullWait = new WaitForSeconds(Mathf.Max(0.02f, cullCheckInterval));
            _backgroundCullRoutine = StartCoroutine(CoCullPassedBackground());
        }

        private IEnumerator CoCullPassedBackground()
        {
            while (true)
            {
                if (!enablePassedBackgroundCulling || _backgroundChunks.Count == 0)
                {
                    _backgroundCullRoutine = null;
                    yield break;
                }

                if (_wheelTransform != null)
                {
                    if (!GameplayManager.IsGameStarted)
                    {
                        yield return _cullWait;
                        continue;
                    }
                    UpdateBackgroundVisibility();
                }

                yield return _cullWait;
            }
        }

        private void UpdateBackgroundVisibility()
        {
            if (_wheelTransform == null) return;
            if (_backgroundChunks.Count == 0) return;

            float wheelForward = GetSignedAxisValue(_wheelTransform.position);
            float moveThreshold = Mathf.Max(0.01f, cullUpdateMoveThreshold);
            if (!float.IsNaN(_lastWheelForwardForCulling) &&
                Mathf.Abs(wheelForward - _lastWheelForwardForCulling) < moveThreshold)
            {
                return;
            }

            _lastWheelForwardForCulling = wheelForward;
            // Keep enough look-ahead so front meshes don't pop in too close to camera.
            float behindDistance = Mathf.Max(0f, cullDistanceBehindWheel);
            float aheadDistance = GameplayManager.IsGameStarted
                ? Mathf.Max(0f, cullDistanceAheadWheel)
                : Mathf.Max(0f, startupCullDistanceAheadWheel);
            float padding = Mathf.Max(0f, cullVisibilityPadding);
            float visibleMin = wheelForward - behindDistance - padding;
            float visibleMax = wheelForward + aheadDistance + padding;

            for (int i = 0; i < _backgroundChunks.Count; i++)
            {
                var chunk = _backgroundChunks[i];
                if (chunk == null) continue;

                bool shouldBeVisible = chunk.MaxForward >= visibleMin && chunk.MinForward <= visibleMax;
                if (chunk.IsVisible == shouldBeVisible) continue;

                SetChunkVisible(chunk, shouldBeVisible);
                chunk.IsVisible = shouldBeVisible;
            }
        }

        private float GetSignedAxisValue(Vector3 worldPos)
        {
            float axisValue = mapForwardAxis == ForwardAxis.X ? worldPos.x : worldPos.z;
            return forwardAxisPositive ? axisValue : -axisValue;
        }

        private float GetSignedRendererMaxForward(Renderer renderer)
        {
            var bounds = renderer.bounds;

            if (mapForwardAxis == ForwardAxis.X)
            {
                return forwardAxisPositive ? bounds.max.x : -bounds.min.x;
            }

            return forwardAxisPositive ? bounds.max.z : -bounds.min.z;
        }

        private float GetSignedRendererMinForward(Renderer renderer)
        {
            var bounds = renderer.bounds;

            if (mapForwardAxis == ForwardAxis.X)
            {
                return forwardAxisPositive ? bounds.min.x : -bounds.max.x;
            }

            return forwardAxisPositive ? bounds.min.z : -bounds.max.z;
        }

        private void ClearBackgroundChunks()
        {
            for (int i = 0; i < _backgroundChunks.Count; i++)
            {
                var chunk = _backgroundChunks[i];
                if (chunk == null || chunk.IsVisible) continue;
                SetChunkVisible(chunk, true);
                chunk.IsVisible = true;
            }

            _backgroundChunks.Clear();
            _lastWheelForwardForCulling = float.NaN;
            StopBackgroundCullRoutine();
        }

        private void StopBackgroundCullRoutine()
        {
            if (_backgroundCullRoutine == null) return;

            StopCoroutine(_backgroundCullRoutine);
            _backgroundCullRoutine = null;
        }

        private void SetChunkVisible(BackgroundChunk chunk, bool visible)
        {
            if (chunk == null) return;

            if (disableWholeBackgroundChunk)
            {
                if (chunk.Root != null && chunk.Root.gameObject.activeSelf != visible)
                {
                    chunk.Root.gameObject.SetActive(visible);
                }
                return;
            }

            if (chunk.Renderers == null) return;
            for (int i = 0; i < chunk.Renderers.Length; i++)
            {
                var renderer = chunk.Renderers[i];
                if (renderer != null && renderer.enabled != visible)
                {
                    renderer.enabled = visible;
                }
            }
        }

        public void PushSegments(int startSegmentIndex, float offsetZ)
        {
            if (startSegmentIndex < 0 || startSegmentIndex >= activeSegments.Count) return;

            for (int i = startSegmentIndex; i < activeSegments.Count; i++)
            {
                var seg = activeSegments[i];
                if (seg != null && seg.Transform != null)
                {
                    seg.Transform.position += new Vector3(0, 0, offsetZ);
                }
            }

            if (lastExitPoint != null)
            {
                // To keep lastExitPoint in sync if we add more segments later (not typical in runtime, but safe)
            }
        }

        private RoadSegment SpawnSegment(float contentLength, float finishLength)
        {
            if (mapData == null || mapData.RoadSegment == null)
            {
                Debug.LogError("MapData is not set or RoadSegment is null.");
                return null;
            }

            RoadSegment segmentPrefab = mapData.RoadSegment;

            RoadSegment newSegment = Instantiate(segmentPrefab, transform);
#if UNITY_EDITOR
            if (!Application.isPlaying)
                UnityEditor.Undo.RegisterCreatedObjectUndo(newSegment.gameObject, "Spawn Segment");
#endif

            newSegment.SetLength(contentLength, finishLength);

            if (lastExitPoint != null && newSegment.EntryPoint != null)
            {
                Vector3 entryOffset = newSegment.Transform.position - newSegment.EntryPoint.position;
                float extraGap = activeSegments.Count > 0 ? segmentGap : 0f;
                newSegment.Transform.position = lastExitPoint.position + entryOffset + Vector3.forward * extraGap;
            }

            lastExitPoint = newSegment.ExitPoint != null ? newSegment.ExitPoint : newSegment.Transform;
            activeSegments.Add(newSegment);

            // Hide RoadBack if this is not the first segment
            if (activeSegments.Count > 1)
            {
                newSegment.HideRoadBack();
            }
            else
            {
                newSegment.ShowRoadBack();
            }

#if UNITY_EDITOR
            if (!Application.isPlaying)
            {
                UnityEditor.EditorUtility.SetDirty(newSegment.gameObject);
                UnityEditor.EditorUtility.SetDirty(newSegment);
            }
#endif

            return newSegment;
        }

        private static void SafeDestroy(Object obj)
        {
            if (obj == null) return;

            if (Application.isPlaying) Destroy(obj);
            else DestroyImmediate(obj);
        }
    }
}
