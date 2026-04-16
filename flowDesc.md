# Luồng hoạt động của chương trình TNVKTC_DHQLDT

1. **Khởi động (Startup):**
   - Chương trình bắt đầu tại `Program.cs`, gọi `Application.Run(new FrmMain())`.
   - `FrmMain` là giao diện chính, nơi quản lý toàn bộ các tính năng tương tác với MicroStation và TerraExplorer.

2. **Giao diện chính (FrmMain):**
   - Cung cấp các menu/nút bấm để gọi các chức năng như xem thông tin đối tượng, cấu hình (màu, font, cell), và đặc biệt là chuyển đổi dữ liệu từ 2D/MicroStation sang 3D/TerraExplorer.
   - Thư mục `Forms/` chứa toàn bộ các form phụ trợ như:
     - `FrmDatCell`, `FrmSetColor`, `FrmChuyenFont`... dùng để thiết lập môi trường.
     - `ConvertTo3D`, `FrmThongTinChuyenDoi`... là các form chính điều khiển quá trình tạo 3D.

3. **Chuyển đổi dữ liệu (Convert Logic):**
   - Khi người dùng kích hoạt chuyển đổi (thường qua `ConvertTo3D` hoặc các nút chức năng), luồng gọi sẽ đi vào thư mục `Logic/`.
   - Các class chính xử lý:
     - `ConvertElementTo3DObject.cs`: Chứa thuật toán phân tích `Element` (đối tượng hình học của MicroStation) và tạo đối tượng 3D tương ứng.
     - `ElementMicroStationToObjectSkyLine.cs`: Cầu nối tạo ra `ObjectSkyLine` (đại diện đối tượng trong TerraExplorer) từ dữ liệu MicroStation.
   - `ChuyenNhanhSang3D.cs` và `TaoHieuUng.cs` xử lý các luồng cụ thể hơn để tăng tốc chuyển đổi và thêm hiệu ứng.

4. **Tổ chức dữ liệu (Models):**
   - Các class trong thư mục `Models/` lưu trữ trạng thái và thuộc tính của các đối tượng trong quá trình chuyển đổi.
   - Ví dụ: `MasterElement3D`, `SlaverElement3D`, `InfomationObject3D` lưu trữ metadata.
   - Các object này đóng vai trò là "container" chứa tọa độ, màu sắc, ID để chuẩn bị truyền từ MicroStation sang TerraExplorer.

5. **Các tiện ích hỗ trợ (Utils):**
   - `LechToaDo.cs` tính toán sự sai lệch hệ tọa độ.
   - `LoadCell.cs` xử lý việc nạp các cell từ MicroStation.
   - `SystemTime.cs` và `dateLC.cs` quản lý các thao tác về thời gian.
   - Các module này cung cấp hàm tĩnh (static) hoặc thư viện dùng chung cho các Forms và Logic.

**Tóm tắt Tối ưu:**
Mã nguồn đã được tổ chức lại theo mô hình MVC thu gọn (hoặc chia tách theo trách nhiệm):
- **Forms**: Chứa UI, giao diện tương tác.
- **Models**: Chứa cấu trúc dữ liệu mô tả đối tượng.
- **Logic**: Chứa toàn bộ nghiệp vụ (business) chuyển đổi MicroStation sang 3D, xử lý sự kiện.
- **Utils**: Chứa các hàm toán học, nạp thư viện dùng chung.
Đồng thời, các khối `catch {}` rỗng đã được bổ sung ghi log lỗi (`Console.WriteLine`) để dễ debug sau này, tránh lỗi ẩn.
