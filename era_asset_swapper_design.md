# Tài Liệu Thiết Kế & Hướng Dẫn Sử Dụng Tool: Era Asset Swapper

## 1. Tổng Quan
**Era Asset Swapper** là Editor Tool chuyên dụng cho dự án Age Evolution Playable Ads. Chức năng chính là thay thế hàng loạt asset con (Mesh, Material, Sprite, AudioClip...) bên trong các Prefab chính (như Gate, Tower, CardItem) từ Thời đại A (VD: t1_a1) sang Thời đại B (VD: t1_a2). Tool thực hiện ghi đè trực tiếp (Destructive Swap) vào Prefab gốc mà **không làm thay đổi** Transform, Component setups gốc để giữ nguyên tính đồng bộ của ContentDataSO và MapDataSO.

## 2. Phân Tích Chức Năng Cốt Lõi
Để đáp ứng yêu cầu đồng bộ và an toàn dữ liệu, tool cần các tính năng sau:
*   **Asset Mapping (Từ điển quy đổi):** Định nghĩa rõ `Asset_Old` sẽ được thay bằng `Asset_New`. Hỗ trợ nhiều type (GameObject, Sprite, Material, Mesh). Tool có tính năng **Auto Match** tự động bắt cặp các asset dựa trên quy ước đặt tên (VD: `_t1_a1` thành `_t1_a2`).
*   **Deep Hierarchy Traversal:** Quét đệ quy toàn bộ con cháu (children) trong các Prefab chính để tìm và thay thế đúng component (MeshFilter, MeshRenderer, SpriteRenderer, Image, v.v.).
*   **Safe Prefab Modification:** Sử dụng `PrefabUtility` để can thiệp vào Prefab mà không cần instantiate ra scene, tránh rác data.
*   **Destructive Swap:** Ghi đè trực tiếp lên Prefab gốc. Không tạo Prefab mới để tránh phải cập nhật reference trong các file cấu hình SO.

## 3. Thiết Kế Giao Diện (UI Layout)
Giao diện tool được chia làm 3 phân vùng chính, thiết kế dạng cửa sổ nổi (Editor Window).

| Phân vùng | Thành phần UI (Nút bấm / Field) | Chức năng chi tiết |
| :--- | :--- | :--- |
| **Zone 1: Database** | `Era Mapping Data` (Object Field) | Nhận file ScriptableObject chứa data map các cặp asset con (Từ Era A -> Era B). |
| | `[Edit Data]` (Button) | Nút mở nhanh ScriptableObject đang chọn để thêm/sửa cặp asset. |
| **Zone 2: Targets** | `Target Mode` (Dropdown) | Chọn chế độ swap: **Single Prefab** hoặc **Folder**. |
| | `Prefab to Swap` (Object Field) | Thả Prefab gốc cần đổi asset vào đây (Nếu chọn Single). |
| | `Target Folder` (Folder Field) | Chọn thư mục chứa nhiều Prefab cần đổi (Nếu chọn Folder). |
| **Zone 3: Actions** | `[Scan & Preview]` (Button) | Nút an toàn. In ra Console log những asset con nào sẽ bị thay đổi bên trong Prefab. |
| | `[Destructive Swap!]` (Button - Đỏ) | Thực thi thay thế asset con và lưu thẳng vào file Prefab. |

## 4. Cấu Trúc Dữ Liệu (ScriptableObject)
Cốt lõi của tool nằm ở file Data. Cần tạo 1 ScriptableObject (VD: `EraMappingProfile`) chứa danh sách các struct/class quy đổi:

*   **Danh sách quy đổi:** `List<AssetPair> mappings`
*   **Tính năng Auto Match:** Hỗ trợ cấu hình Original Suffix (vd: `_t1_a1`) và Replacement Suffix (vd: `_t1_a2`). Khi ấn Auto Match, tool sẽ quét 2 thư mục và nối cặp dựa trên prefix chung.

## 5. Hướng Dẫn Sử Dụng Tool

**Bước 1: Chuẩn bị dữ liệu quy đổi (Mapping Data)**
1. Click chuột phải vào tab Project -> `Create > Age Evolution > Era Mapping Profile`.
2. Gán thư mục chứa model/sprite của Era A vào `Original Folder`, Era B vào `Replacement Folder`.
3. Nhập hậu tố tương ứng (VD: `_t1_a1` và `_t1_a2`) rồi bấm `[Auto Match by Name]`.

**Bước 2: Nạp dữ liệu vào Tool**
1. Mở tool tại thanh menu trên cùng: `Tools > Age Evolution > Era Asset Swapper`.
2. Kéo thả file Profile vừa tạo vào ô **Era Mapping Data**.

**Bước 3: Chọn mục tiêu và Thực thi**
1. Ở mục **Target Mode**, chọn chế độ **Folder** (chọn folder chứa các Prefab Gate, Tower, Card).
2. Bấm **[Scan & Preview]** để kiểm tra log, đảm bảo tool bắt đúng các component bên trong Prefab cần thay.
3. Bấm **[Destructive Swap!]** để hoàn thành việc hoán đổi. Sau khi xuất Playable, bạn có thể dùng Git Discard để revert lại trạng thái ban đầu.

## 6. Lưu ý tối ưu cho Luna Playable
*   **Vertex / Triangle Count:** Hãy đảm bảo các Mesh thay thế đã được tối ưu lưới. Không dùng chung một mức độ chi tiết (LOD) quá cao cho playable.
*   **Clean References:** Tool thay thế asset trực tiếp vào component. Hãy kiểm tra các mảng (Array/List) nếu code custom của bạn vô tình giữ reference cứng tới ảnh/mesh cũ.
