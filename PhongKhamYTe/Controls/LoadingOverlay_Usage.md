# LoadingOverlay Control - Usage Guide

## Overview

The `LoadingOverlay` control provides a semi-transparent overlay with an animated spinner to indicate background operations and prevent user interaction during database operations.

## Features

- ✅ Semi-transparent background (Color.FromArgb(128, 0, 0, 0))
- ✅ Animated circular spinner with trail effect
- ✅ Customizable loading message
- ✅ Automatic form disabling during operation
- ✅ Smooth 33 FPS animation
- ✅ Easy integration with DatabaseHelper

## Basic Usage

### Method 1: Using DatabaseHelperExtensions (Recommended)

The easiest way to use the loading overlay is through the extension methods:

```csharp
using PhongKhamYTe.Helpers;

// In your form class:
private void LoadData()
{
    try
    {
        // Execute stored procedure with loading indicator
        DataTable dt = this.ExecuteSPWithLoading(
            "sp_GetAllBenhNhan",
            "Đang tải danh sách bệnh nhân..."
        );
        
        dgvBenhNhan.DataSource = dt;
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}

private void SaveData()
{
    try
    {
        // Execute non-query with loading indicator
        int result = this.ExecuteNonQueryWithLoading(
            "sp_ThemBenhNhan",
            "Đang lưu thông tin bệnh nhân...",
            DatabaseHelper.CreateParameter("@TenBN", txtTenBN.Text),
            DatabaseHelper.CreateParameter("@CCCD", txtCCCD.Text)
        );
        
        if (result > 0)
        {
            MessageBox.Show("Lưu thành công!", "Thông báo");
        }
    }
    catch (Exception ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
            MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
```

### Method 2: Using ExecuteWithLoading for Complex Operations

For operations that involve multiple steps:

```csharp
private void ComplexOperation()
{
    bool success = this.ExecuteWithLoading(() =>
    {
        // Step 1: Validate data
        if (string.IsNullOrEmpty(txtTenBN.Text))
        {
            throw new Exception("Vui lòng nhập tên bệnh nhân");
        }
        
        // Step 2: Execute database operation
        DataTable dt = DatabaseHelper.ExecuteSP("sp_ThemBenhNhan",
            DatabaseHelper.CreateParameter("@TenBN", txtTenBN.Text),
            DatabaseHelper.CreateParameter("@CCCD", txtCCCD.Text)
        );
        
        // Step 3: Process result
        if (dt.Rows.Count > 0)
        {
            int maBN = Convert.ToInt32(dt.Rows[0]["MaBN"]);
            MessageBox.Show($"Đã thêm bệnh nhân mã {maBN}", "Thành công");
        }
    },
    "Đang xử lý...",
    "Không thể thêm bệnh nhân"
    );
    
    if (success)
    {
        LoadData(); // Refresh data
    }
}
```

### Method 3: Manual Control (Advanced)

For full control over the overlay:

```csharp
using PhongKhamYTe.Controls;

public class MyForm : Form
{
    private LoadingOverlay loadingOverlay;
    
    public MyForm()
    {
        InitializeComponent();
        
        // Create loading overlay
        loadingOverlay = LoadingOverlay.CreateForForm(this);
    }
    
    private void PerformOperation()
    {
        try
        {
            // Show loading overlay
            loadingOverlay.Show("Đang xử lý dữ liệu...");
            
            // Perform database operation
            DataTable dt = DatabaseHelper.ExecuteSP("sp_GetData");
            
            // Process data
            ProcessData(dt);
            
            // Hide loading overlay
            loadingOverlay.Hide();
            
            MessageBox.Show("Hoàn tất!", "Thông báo");
        }
        catch (Exception ex)
        {
            // Always hide overlay in case of error
            loadingOverlay.Hide();
            
            MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", 
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
```

## Customization

### Change Loading Message

```csharp
// During show
loadingOverlay.Show("Đang tải dữ liệu...");

// Or set property
loadingOverlay.LoadingMessage = "Đang lưu...";
loadingOverlay.Show();
```

### Custom Messages for Different Operations

```csharp
// Loading data
this.ExecuteSPWithLoading("sp_GetData", "Đang tải dữ liệu...");

// Saving data
this.ExecuteNonQueryWithLoading("sp_SaveData", "Đang lưu...");

// Deleting data
this.ExecuteNonQueryWithLoading("sp_DeleteData", "Đang xóa...");

// Searching
this.ExecuteSPWithLoading("sp_Search", "Đang tìm kiếm...");

// Printing
this.ExecuteWithLoading(() => PrintDocument(), "Đang in...");
```

## Best Practices

### ✅ DO:

1. **Always use try-catch-finally** when manually controlling the overlay:
   ```csharp
   try
   {
       loadingOverlay.Show();
       // ... operation ...
   }
   finally
   {
       loadingOverlay.Hide();
   }
   ```

2. **Use descriptive messages** that tell users what's happening:
   ```csharp
   this.ExecuteSPWithLoading("sp_GetBenhNhan", "Đang tải danh sách bệnh nhân...");
   ```

3. **Use extension methods** for simple database operations:
   ```csharp
   DataTable dt = this.ExecuteSPWithLoading("sp_GetData", "Đang tải...");
   ```

### ❌ DON'T:

1. **Don't forget to hide the overlay** in error cases:
   ```csharp
   // BAD
   loadingOverlay.Show();
   DatabaseHelper.ExecuteSP("sp_Data"); // If this throws, overlay stays visible!
   loadingOverlay.Hide();
   
   // GOOD
   try
   {
       loadingOverlay.Show();
       DatabaseHelper.ExecuteSP("sp_Data");
   }
   finally
   {
       loadingOverlay.Hide();
   }
   ```

2. **Don't use for very quick operations** (< 500ms):
   ```csharp
   // BAD - overlay flashes too quickly
   this.ExecuteSPWithLoading("sp_QuickLookup", "Đang tải...");
   
   // GOOD - no overlay for quick operations
   DataTable dt = DatabaseHelper.ExecuteSP("sp_QuickLookup");
   ```

3. **Don't nest loading overlays**:
   ```csharp
   // BAD
   this.ExecuteWithLoading(() =>
   {
       this.ExecuteWithLoading(() => { }); // Nested!
   });
   ```

## Integration Examples

### Example 1: frmDatLichKham

```csharp
private void btnTim_Click(object sender, EventArgs e)
{
    DataTable dt = this.ExecuteSPWithLoading(
        "sp_TimBenhNhan",
        "Đang tìm kiếm bệnh nhân...",
        DatabaseHelper.CreateParameter("@TimKiem", txtTimKiem.Text)
    );
    
    if (dt.Rows.Count > 0)
    {
        // Display patient info
        DisplayPatientInfo(dt.Rows[0]);
    }
    else
    {
        MessageBox.Show("Không tìm thấy bệnh nhân", "Thông báo");
    }
}

private void btnTaoDot_Click(object sender, EventArgs e)
{
    bool success = this.ExecuteWithLoading(() =>
    {
        // Create appointment
        DataTable dt = DatabaseHelper.ExecuteSP("sp_TaoDotKham",
            DatabaseHelper.CreateParameter("@MaBN", currentMaBN),
            DatabaseHelper.CreateParameter("@LoaiDot", selectedQuyTrinh)
        );
        
        if (dt.Rows.Count > 0)
        {
            string maDot = dt.Rows[0]["MaDot"].ToString();
            MessageBox.Show($"Đã tạo đợt khám {maDot}", "Thành công");
        }
    },
    "Đang tạo đợt khám...",
    "Không thể tạo đợt khám"
    );
}
```

### Example 2: frmPhieuKham

```csharp
private void LoadLichKhamHomNay()
{
    DataTable dt = this.ExecuteSPWithLoading(
        "sp_LayLichKhamHomNay",
        "Đang tải lịch khám...",
        DatabaseHelper.CreateParameter("@MaBS", SessionManager.MaNhanVien)
    );
    
    dgvLichKham.DataSource = dt;
}

private void btnLuuKetQua_Click(object sender, EventArgs e)
{
    bool success = this.ExecuteWithLoading(() =>
    {
        DatabaseHelper.ExecuteNonQuery("sp_NhapKetQuaKham",
            DatabaseHelper.CreateParameter("@MaLich", currentMaLich),
            DatabaseHelper.CreateParameter("@TrieuChung", txtTrieuChung.Text),
            DatabaseHelper.CreateParameter("@ChanDoan", txtChanDoan.Text),
            DatabaseHelper.CreateParameter("@GhiChu", txtGhiChu.Text)
        );
        
        MessageBox.Show("Đã lưu kết quả khám", "Thành công");
        LoadLichKhamHomNay(); // Refresh
    },
    "Đang lưu kết quả khám...",
    "Không thể lưu kết quả khám"
    );
}
```

### Example 3: frmQuanLyNhanSu

```csharp
private void LoadDanhSachBenhNhan()
{
    DataTable dt = this.ExecuteSPWithLoading(
        "sp_GetAllBenhNhan",
        "Đang tải danh sách bệnh nhân..."
    );
    
    dgvBenhNhan.DataSource = dt;
}

private void btnXoa_Click(object sender, EventArgs e)
{
    if (MessageBox.Show("Bạn có chắc muốn xóa bệnh nhân này?", 
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
    {
        bool success = this.ExecuteWithLoading(() =>
        {
            DatabaseHelper.ExecuteNonQuery("sp_XoaMem_BenhNhan",
                DatabaseHelper.CreateParameter("@MaBN", selectedMaBN)
            );
            
            MessageBox.Show("Đã xóa bệnh nhân", "Thành công");
            LoadDanhSachBenhNhan(); // Refresh
        },
        "Đang xóa bệnh nhân...",
        "Không thể xóa bệnh nhân"
        );
    }
}
```

## Technical Details

### Properties

- **LoadingMessage** (string): The message displayed below the spinner
- **BackColor**: Semi-transparent black (Color.FromArgb(128, 0, 0, 0))
- **Dock**: DockStyle.Fill (covers entire form)
- **Visible**: false (hidden by default)

### Methods

- **Show(string message = null)**: Shows the overlay with optional message
- **Hide()**: Hides the overlay
- **CreateForForm(Form parentForm)**: Static method to create and add overlay to a form

### Animation

- **Frame Rate**: ~33 FPS (30ms interval)
- **Spinner Size**: 48x48 pixels
- **Spinner Thickness**: 4 pixels
- **Trail Effect**: 8 arc segments with decreasing opacity

## Requirements Satisfied

✅ **Requirement 12.10 (NFR-04.7)**: Hệ thống phải hiển thị trạng thái loading khi thực hiện thao tác mất thời gian

- Semi-transparent panel prevents user interaction
- Animated spinner provides visual feedback
- Customizable message informs user of current operation
- Easy integration with all database operations
- Automatic form disabling during operation
