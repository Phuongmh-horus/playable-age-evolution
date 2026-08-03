# Phân tích chức năng Capacity Increase Gate

Hệ thống **Capacity Increase Gate** (Cổng tăng quân/nâng cấp) là một tính năng đặc biệt trong game, nơi người chơi tiêu thụ lượng tiền (coin) hiện có để mở các thẻ nâng cấp (card). Khi mua được các thẻ, cổng (đường hầm) sẽ tự động giãn dài ra, kéo theo các hiệu ứng Bullet Time và hoạt ảnh AAA mượt mà.

Dưới đây là phân tích chi tiết về logic, luồng hoạt động (từ lúc trước khi vào đến khi ra khỏi gate) và setup Inspector/Prefab.

---

## 1. Setup trên Prefab & Inspector
Dựa vào hình ảnh Inspector và mã nguồn, `CapacityIncreaseGate` có rất nhiều thông số được tinh chỉnh cho Game Feel (AAA).

* **Trigger & Mesh**:
  * `mainRoad`: Đoạn đường hầm (mesh) sẽ được scale Z theo số lượng thẻ mua được.
  * Các Trigger vật lý (Transform/GameObject) đặt dọc theo chiều Z của cổng:
    * `Enter Trigger`: Bắt đầu bước vào gate, áp dụng tốc độ mới.
    * `Coin Fly Trigger`: Vị trí kích hoạt hút tiền từ UI bay vào cổng.
    * `Card Purchase Trigger`: Kích hoạt hiển thị giao diện UI mua thẻ.
    * `Exit Camera Trigger`: Thoát khỏi góc nhìn camera đặc biệt (Space Gate).
    * `Slowdown / Post Gate Slow Trigger`: Vị trí kích hoạt Bullet Time (giảm tốc xe).
    * `Prepare Exit Trigger`: Kích hoạt VFX chuẩn bị ra khỏi hầm.
    * `Exit Trigger`: Đánh dấu đã qua cổng hoàn toàn, tổng kết lại số thẻ và khôi phục gameplay.
* **Road Extension (Giãn đường)**:
  * `Min Road Length`: Độ dài cơ bản tối thiểu khi chưa mua thẻ nào.
  * `Cards Per Extension Step` & `Length Per Extension Step`: Tỉ lệ quy đổi bao nhiêu thẻ thì được giãn thêm 1 nhịp (`Step`), mỗi nhịp dài bao nhiêu đơn vị.
* **AAA Road Extension Effect (Hiệu ứng bung đường)**:
  * `Road Step Visual Duration`, `Overlap Ratio`, `Squash Force`: Điều khiển hoạt ảnh giãn Z kết hợp bóp méo X,Y (Squash & Stretch) để tạo cảm giác giật và nảy (Ease.OutBack) rất mượt mà.
* **AAA Bullet Time (Làm chậm)**:
  * `Post Gate Slowdown Ratio`: Tỷ lệ giảm tốc xe (ví dụ 0.25 = chạy bằng 25% tốc độ gốc) để có thời gian chờ UI mở thẻ.
  * `Slowdown Distance Before Exit`: Mốc khoảng cách ngay trước Exit để bắt đầu giảm tốc độ.
* **Material Tiling Compensation**: Tự động tính toán lại Scale Texture (Tiling) để khi đoạn đường kéo dài ra, texture không bị biến dạng kéo giãn.

---

## 2. Luồng hoạt động chi tiết (Flow)

Dưới đây là flow chi tiết từ trước khi Wheel (xe) chạm cổng cho đến lúc quay trở lại gameplay bình thường.

### Giai đoạn 1: Khởi tạo (Initialization)
- Khi Gate được spawn ra map, hàm `Initialize()` được gọi.
- Lưu lại các thông số gốc (Tiling Texture của mặt đường).
- Thiết lập độ dài ban đầu của hầm là `Min Road Length`.
- Trong frame `Update()` đầu tiên (sau khi xác định được vị trí `landingPoint`), gate sẽ thực hiện **đẩy dồn các đoạn đường phía trước đi một khoảng bằng `Min Road Length`** để nhường không gian vật lý cho đường hầm.

### Giai đoạn 2: Bắt đầu tiếp cận cổng (Enter)
- Khi mũi xe (Wheel) chạm vào Gate (`HandleWheelCollision`), cờ `_hasActivated` bật lên. Cổng bắt đầu quá trình tính toán thông số (Quãng đường sẽ mở rộng tối đa, Tốc độ của xe trong hầm...).
- Xe vượt qua mốc **`Coin Fly Trigger`**: 
  - Kích hoạt `StartCoinFlyEffect()`. 
  - **Tạm dừng tấn công**: Game gọi `CharacterManager.StopAttacks()` và vô hiệu hóa Drone để xe đi an toàn.
  - Chuyển góc camera sang `SpaceGate` (Camera hút sâu vào hầm).
  - Tiền (coin) từ UI bắt đầu tách ra và bay vào các vị trí (`coinFlyPoints`) ở trên cổng. 
- Xe vượt qua mốc **`Enter Trigger`**: 
  - Xe bị áp đặt một tốc độ cố định mới (`_targetGateSpeed`). Tốc độ này được tính toán sao cho đi hết toàn bộ chiều dài hầm đúng bằng tổng thời gian đã dự tính.
  - Bật âm thanh `Tunnel Ambience` (tiếng ù ù trong hầm).

### Giai đoạn 3: Trong cổng - Xử lý mua thẻ & Nới rộng đường
Đây là giai đoạn xử lý chính, được đo lường chính xác bằng khoảng cách (Distance Sync).
- Xe đi qua mốc **`Card Purchase Trigger`**:
  - Gọi sự kiện lên UI `GameEventBus.OnCapacityGateStarted`, hiển thị danh sách các thẻ có thể mua.
  - Tính toán quãng đường sẽ chia làm bao nhiêu nhịp nạp thẻ (`_progressCardSteps`). Mỗi nhịp ứng với 1 đoạn đường (`_distancePerPurchaseStep`).
- **Update tiến độ thẻ theo khoảng cách xe chạy (`UpdateCapacityCardProgressByDistance`)**:
  - Mỗi khi xe tiến lên, thanh tiến trình của thẻ hiện tại cũng tăng theo. 
  - Khi xe đi đủ quãng đường của một thẻ -> coi như nạp xong 1 thẻ, kích hoạt **Mua thẻ (`OnItemArrived` -> `TryPurchaseCards`)**. Tiền bị trừ đi, thẻ chuyển sang trạng thái "Đã sở hữu".
- **Hiệu ứng bung đường hầm (`AnimateRoadIndependentAsync` / `ExtendMainRoadStep`)**:
  - Ứng với mỗi thẻ mới mua được, hệ thống sẽ chèn thêm 1 nhịp giãn đường.
  - Khối mesh `mainRoad` sẽ được tween dài ra (Scale Z), đồng thời sử dụng cơ chế **Squash & Stretch** (bóp nhỏ trục X,Y) để tạo cảm giác giật lực mạnh (AAA Feel).
  - Khi đường giãn ra, cái đích đến cuối cùng (`Exit Trigger`) cũng được dịch chuyển lùi dần về phía sau để kéo dài thời gian xe chạy trong hầm.

### Giai đoạn 4: Chuẩn bị ra khỏi cổng (Bullet Time)
- Xe chạm mốc **`Exit Camera Trigger`**: 
  - Trả Camera từ `SpaceGate` về lại trạng thái ban đầu (`FollowPlayer`).
- Xe chạm **`Prepare Exit Trigger`**: 
  - Bắn hiệu ứng vỡ hạt (Break) báo hiệu sắp thoát hầm.
- Xe chạm mốc **`Slowdown / Runtime Threshold`** (Cách đích 1 khoảng `Slowdown Distance Before Exit`): 
  - Kích hoạt **Bullet Time**. Tốc độ xe giảm đột ngột (còn khoảng 25% - 30% tuỳ config `Post Gate Slowdown Ratio`) để xe trôi lờ đờ, nhường thời lượng cho UI có đủ thời gian trình diễn hoạt ảnh "Nhận Thẻ", "Ghép Thẻ".

### Giai đoạn 5: Rời cổng và Khôi phục Gameplay (Exit)
- Cuối cùng, xe cán qua **`Exit Trigger`**:
  - Fade out (tắt dần) âm thanh của hầm.
  - Kích hoạt đóng UI (`HideAndDetachHUD()`), tổng kết các thẻ cao nhất ở mỗi slot đã mua và bắn event `OnCapacityGateFinished` để trao thưởng sức mạnh cho người chơi.
  - Gọi kịch bản `PostExitBulletTimeRoutine`: Xe tiếp tục đợi trôi lờ đờ thêm một khoảng nhỏ (`bulletTimeBaseWait` + thời gian nạp hiệu ứng thẻ).
  - Khi xem xong mọi hiệu ứng, gọi `RestoreGateSpeedAndResume()`:
    - Trả lại tốc độ gốc cho xe (`ForwardSpeed`).
    - Gọi lại `CharacterManager.StartAttacks()` và kích hoạt lại Drone để quân lính tiếp tục bắn súng bình thường.
  - Trạng thái Gate được dọn dẹp (Reset) sẵn sàng cho pool tái sử dụng.

---

## 3. Tóm tắt các Module quan trọng

1. **Card Purchase (Logic mua thẻ)**: Tuân thủ rule mở Slot (Cell). Cổng có 3 Cell (Slot). Xe phải mua hết các thẻ cấp thấp ở Slot 1 thì mới mở khóa Cell 2, rồi đến Cell 3.
2. **AAA Squash & Extend**: Khác với scale bình thường, game dùng thư viện `LitMotion` áp dụng đường cong `Ease.OutBack`, tính toán theo trục Z và nghịch đảo với X, Y để đường hầm giãn ra như một nhịp thở hoặc nhịp tim. Đồng bộ tuyệt đối điểm đến (ExitTrigger) liên tục theo Scale Z. Đổi sang dotween và coroutine để phù hợp với playable/luna. Chú ý hạn chế coroutine lồng nhau, coroutine lồng trong vòng for, vòng if.
3. **Bullet Time & Speed Control**: Gate là hệ thống tự động thầu toàn bộ Quyền điều khiển tốc độ của xe. Nó override `ForwardSpeed`, ép xe đi theo vận tốc chỉ định và làm chậm xe hoàn toàn bằng code ở cuối cổng để matching hoàn hảo với thời lượng trình diễn của UI mà không cần gọi `Time.timeScale` (ảnh hưởng tới toàn bộ game).
4. **Tính năng đồng bộ Distance**: Toàn bộ quá trình từ lúc xe chạy nhanh cho tới việc tiêu xu và mở thẻ đều được đồng bộ trên cùng 1 trục Z (`distancePerPurchaseStep`), để bảo đảm xe không chạy ra khỏi hầm trước khi tiêu hết tiền.

