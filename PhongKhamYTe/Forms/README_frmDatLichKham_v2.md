# Form Đặt Lịch Khám v2 - Tài Liệu

## Tổng Quan

Form đặt lịch khám phiên bản 2 với UI/UX được thiết kế lại hoàn toàn, giữ nguyên toàn bộ nghiệp vụ của phiên bản cũ.

## Cải Tiến So Với v1

### 1. **Layout**
- ✅ Layout 2 cột (40% - 60%) thay vì step-by-step dọc
- ✅ Cột trái: 3 cards (Tìm BN, Chọn QT, Ngày khám)
- ✅ Cột phải: 1 card (Danh sách bác sĩ với filter)
- ✅ Action bar sticky ở dưới cùng

### 2. **UI/UX**
- ✅ Card-based design với màu sắc rõ ràng
- ✅ Visual feedback tốt hơn (active state, hover effect)
- ✅ Badge trạng thái bác sĩ với màu nền
- ✅ Cảnh báo đợt cũ compact hơn
- ✅ Filter bar rõ ràng với 3 dropdown

### 3. **Phân Quyền**
- ✅ **Lễ tân** và **Quản lý** đều có thể đặt lịch khám
- ✅ Kiểm tra phân quyền trước khi lưu

## Cấu Trúc File

```
PhongKhamYTe/Forms/
├── frmDatLichKham_v2.cs              (Logic chính)
├── frmDatLichKham_v2.Designer.cs     (UI design)
└── README_frmDatLichKham_v2.md       (Tài liệu này)
```

## Nghiệp Vụ

### **Bước 1: Tìm/Thêm Bệnh Nhân**
1. Nhập CCCD hoặc SĐT → Nhấn "Tìm"
2. Nếu tìm thấy:
   - Hiển thị thông tin bệnh nhân
   - Kiểm tra đợt khám cũ
   - Nếu có đợt cũ → Hiển thị cảnh báo + 2 lựa chọn
3. Nếu không tìm thấy:
   - Nhấn "Thêm BN" để mở dialog thêm mới

### **Bước 2: Chọn Quy Trình**
- **QT1 - Khám Chuẩn Đoán**: Chọn 1 bác sĩ chuẩn đoán
- **QT2 - Tự Chọn Chuyên Khoa**: Chọn nhiều bác sĩ chuyên khoa
- Visual feedback: Card được chọn có màu xanh

### **Bước 3: Chọn Ngày Khám**
- Chọn ngày khám (không được quá khứ)
- Tự động load danh sách bác sĩ khi chọn ngày

### **Bước 4: Chọn Bác Sĩ**
- Filter theo: Tên, Chuyên khoa, Trạng thái
- Badge "Đã chọn: X bác sĩ"
- Trạng thái bác sĩ:
  - 🟢 **Sẵn sàng**: Có thể chọn
  - 🟡 **Bận**: Có thể chọn nhưng cảnh báo
  - 🔴 **Nghỉ**: Không thể chọn
- QT1: Click chọn 1 row
- QT2: Checkbox chọn nhiều row

### **Bước 5: Lưu Lịch Khám**
- Validate tất cả dữ liệu
- Tạo đợt khám (nếu chưa có)
- Tạo lịch khám cho từng bác sĩ
- Hiển thị thông báo thành công
- Hỏi có muốn đặt lịch mới không

## Stored Procedures Sử Dụng

1. `sp_TimBenhNhan` - Tìm bệnh nhân
2. `sp_ThemBenhNhan` - Thêm bệnh nhân mới (qua dialog)
3. `sp_KiemTraDotDangMo` - Kiểm tra đợt khám đang mở
4. `sp_GetBacSiKhaDung` - Lấy danh sách bác sĩ khả dụng
5. `sp_TaoDotKham` - Tạo đợt khám
6. `sp_TaoLichKhamTrongDot` - Tạo lịch khám trong đợt
7. `sp_InPhieuHen` - In phiếu hẹn (qua PrintHelper)

## Validation

### **Bệnh Nhân:**
- CCCD hoặc SĐT không rỗng

### **Quy Trình:**
- Phải chọn QT1 hoặc QT2

### **Bác Sĩ:**
- Phải chọn ít nhất 1 bác sĩ
- QT1: Chỉ chọn đúng 1 bác sĩ
- Không chọn bác sĩ đang nghỉ

### **Ngày Khám:**
- Không được trong quá khứ

### **Phân Quyền:**
- Chỉ Lễ tân hoặc Quản lý mới được tạo lịch

## Màu Sắc

```csharp
// Background
Background: #F0F2F5
Card: #FFFFFF
CardActive: #E7F3FF

// Text
Primary: #050505
Secondary: #65676B

// Buttons
PrimaryButton: #2D9CDB
SecondaryButton: #E7F3FF (text: #2D9CDB)
SuccessButton: #42B72A
GhostButton: #FFFFFF (border: #CED0D4)

// Status
Success: #D4EDDA (text: #155724)
Warning: #FFF3CD (text: #856404)
Danger: #F8D7DA (text: #721C24)
Info: #FFF3E0 (text: #E65100)
```

## Cách Sử Dụng

### **Mở Form:**
```csharp
var frm = new frmDatLichKham_v2();
frm.ShowDialog();
```

### **Tích Hợp Vào Menu:**
```csharp
// Trong Mainform hoặc frmTrangChu
private void btnDatLichKham_Click(object sender, EventArgs e)
{
    var frm = new frmDatLichKham_v2();
    frm.ShowDialog();
}
```

## Testing

### **Test Cases:**

1. **TC01: Tìm bệnh nhân thành công**
   - Input: CCCD hợp lệ
   - Expected: Hiển thị thông tin bệnh nhân

2. **TC02: Tìm bệnh nhân không tồn tại**
   - Input: CCCD không tồn tại
   - Expected: Thông báo không tìm thấy

3. **TC03: Bệnh nhân có đợt cũ**
   - Input: CCCD có đợt đang mở
   - Expected: Hiển thị cảnh báo + 2 nút

4. **TC04: Chọn QT1 và đặt lịch**
   - Input: Chọn QT1 + 1 bác sĩ + ngày khám
   - Expected: Tạo đợt thành công

5. **TC05: Chọn QT2 và đặt lịch**
   - Input: Chọn QT2 + nhiều bác sĩ + ngày khám
   - Expected: Tạo đợt thành công

6. **TC06: Validation ngày quá khứ**
   - Input: Chọn ngày trong quá khứ
   - Expected: Thông báo lỗi

7. **TC07: Validation không chọn bác sĩ**
   - Input: Không chọn bác sĩ
   - Expected: Thông báo lỗi

8. **TC08: Filter bác sĩ**
   - Input: Nhập tên bác sĩ vào filter
   - Expected: Danh sách được lọc

9. **TC09: Phân quyền**
   - Input: User không phải Lễ tân/Quản lý
   - Expected: Thông báo không có quyền

10. **TC10: In phiếu hẹn**
    - Input: Sau khi đặt lịch thành công
    - Expected: In phiếu hẹn

## Known Issues

- ⚠️ Chưa có dialog riêng cho kết quả đặt lịch (hiện dùng MessageBox)
- ⚠️ Chưa có loading state khi gọi SP
- ⚠️ Chưa có debounce cho filter textbox

## Roadmap

### **Phase 2:**
- [ ] Tạo dialog kết quả đặt lịch (dlgKetQuaDatLich)
- [ ] Thêm loading overlay khi gọi SP
- [ ] Debounce filter textbox (300ms)
- [ ] Thêm tooltip cho các nút
- [ ] Keyboard shortcuts (Ctrl+S để lưu, F5 để làm mới)

### **Phase 3:**
- [ ] Export danh sách lịch khám ra Excel
- [ ] Gửi SMS/Email thông báo cho bệnh nhân
- [ ] Lịch sử đặt lịch của bệnh nhân
- [ ] Thống kê số lượng lịch khám theo ngày/tuần/tháng

## Liên Hệ

Nếu có vấn đề hoặc câu hỏi, vui lòng liên hệ team phát triển.

---

**Version:** 2.0  
**Last Updated:** 13/05/2026  
**Author:** Kiro AI Assistant
