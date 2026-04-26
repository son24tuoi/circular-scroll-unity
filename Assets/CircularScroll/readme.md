#### Hướng dẫn cài đặt nhanh

1. Gắn script `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` vào *GameObject* có chứa *ScrollRect* (đặt nơi khác cũng được 😅).

2. Kéo các biến `ScrollRect` và `ContentRT` cho `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` trên cửa sổ Inspector. Khai báo số lượng hiển thị danh sách tối đa vào `TotalItems` (hoặc set bằng code). Các biến khác hiện trên Inspector sẽ tự động cập nhật.

3. Cấu hình các UI item trong danh sách làm object con của game object *Content* (nên để số lượng vừa đủ kín vùng nhìn - Viewport)

4. Cấu hình `CircularScrollVertical.cs`/`CircularScrollHorizontal.cs` bằng hàm `Init()` với tham số là hàm callback cập nhật dữ liệu. Xem script mẫu `ItemLoader.cs` và scene mẫu *Scene_CircularScroll.*

5. Get danh sách các UI item trong *Content* bằng hàm `TryGetComponentsInContentChildren()` . Xem script mẫu `ItemLoader.cs` và scene mẫu *Scene_CircularScroll.*