using UnityEngine;

namespace GamePlay.ComponentSystems
{
#if UNITY_EDITOR
    [RequireComponent(typeof(LODGroup))]
    [ExecuteAlways]
#endif
    public class PlayableLODManager : MonoBehaviour
    {
        [Header("Distance Thresholds (Z Axis)")]
        [Tooltip("Z Position below which the Near profile is used")]
        public float zNearThreshold = 150f;
        [Tooltip("Z Position below which the Mid profile is used")]
        public float zMidThreshold = 300f;

        [Header("LOD 0 (High Detail) Transition Heights")]
        public float nearLOD0 = 0.6f;
        public float midLOD0 = 0.5f;
        public float farLOD0 = 0.3f;

        [Header("LOD 1 (Medium Detail) Transition Heights")]
        public float nearLOD1 = 0.3f;
        public float midLOD1 = 0.2f;
        public float farLOD1 = 0.1f;

        [Header("LOD 2 (Low Detail) Transition Heights")]
        public float nearLOD2 = 0.06f;
        public float midLOD2 = 0.03f;
        public float farLOD2 = 0.01f;

        private void Start()
        {
            if (Application.isPlaying) ApplyLODSettings();
        }

#if UNITY_EDITOR
        private void Update()
        {
            if (!Application.isPlaying)
            {
                ApplyLODSettings();
            }
        }
#endif

        [ContextMenu("Apply LOD Settings Now")]
        public void ApplyLODSettings()
        {
#if UNITY_EDITOR
            LODGroup lodGroup = GetComponent<LODGroup>();
            if (lodGroup == null) return;

            LOD[] lods = lodGroup.GetLODs();
            if (lods == null || lods.Length == 0) return;

            float zPos = transform.position.z;
            
            float targetLOD0 = nearLOD0;
            float targetLOD1 = nearLOD1;
            float targetLOD2 = nearLOD2;

            if (zPos >= zMidThreshold)
            {
                // Far profile (TowerZone)
                targetLOD0 = farLOD0;
                targetLOD1 = farLOD1;
                targetLOD2 = farLOD2;
            }
            else if (zPos >= zNearThreshold)
            {
                // Mid profile
                targetLOD0 = midLOD0;
                targetLOD1 = midLOD1;
                targetLOD2 = midLOD2;
            }
            // Else Near profile (defaults)

            bool changed = false;
            if (lods.Length > 0 && !Mathf.Approximately(lods[0].screenRelativeTransitionHeight, targetLOD0)) { lods[0].screenRelativeTransitionHeight = targetLOD0; changed = true; }
            if (lods.Length > 1 && !Mathf.Approximately(lods[1].screenRelativeTransitionHeight, targetLOD1)) { lods[1].screenRelativeTransitionHeight = targetLOD1; changed = true; }
            if (lods.Length > 2 && !Mathf.Approximately(lods[2].screenRelativeTransitionHeight, targetLOD2)) { lods[2].screenRelativeTransitionHeight = targetLOD2; changed = true; }

            if (changed)
            {
                lodGroup.SetLODs(lods);
                UnityEditor.EditorUtility.SetDirty(lodGroup);
                UnityEditor.EditorUtility.SetDirty(gameObject);
            }
#endif
        }
    }
}
