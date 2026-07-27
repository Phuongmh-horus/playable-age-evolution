using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

namespace GamePlay.Map
{
    /// <summary>
    /// Script Editor-only để lưu thông tin liên kết ItemUnit với ContentDataSO.
    /// Cho phép cập nhật toạ độ và scale từ Scene lưu ngược lại file SO.
    /// </summary>
    [ExecuteInEditMode]
    public class ContentDataLinker : MonoBehaviour
    {
        [Header("SO Link")]
        public ContentDataSO SourceDataSO;
        [Tooltip("Chỉ số của Segment. Nếu là -1, tức là vật phẩm này thuộc danh sách Legacy (SpawnableObjects ngoài cùng).")]
        public int SegmentIndex = -1;
        [Tooltip("Chỉ số của ItemUnit trong danh sách của Segment (hoặc Legacy).")]
        public int ItemIndex = -1;
        
        [Header("Original Settings")]
        public float OriginalPositionOnMap;
        public Vector3 OriginalScale;

        public void Link(ContentDataSO so, int segmentIdx, int itemIdx, float pos, Vector3 scale)
        {
            SourceDataSO = so;
            SegmentIndex = segmentIdx;
            ItemIndex = itemIdx;
            OriginalPositionOnMap = pos;
            OriginalScale = scale;
        }

#if UNITY_EDITOR
        private void OnDrawGizmosSelected()
        {
            if (SourceDataSO != null)
            {
                string info = $"SO: {SourceDataSO.name}\n";
                info += SegmentIndex >= 0 ? $"Segment: {SegmentIndex}\n" : "Legacy Content (Tower)\n";
                info += $"Item Index: {ItemIndex}";
                GUIStyle style = new GUIStyle();
                style.normal.textColor = Color.yellow;
                style.fontSize = 12;
                style.fontStyle = FontStyle.Bold;
                Handles.Label(transform.position + Vector3.up * 2f, info, style);
            }
        }
#endif
    }
}
