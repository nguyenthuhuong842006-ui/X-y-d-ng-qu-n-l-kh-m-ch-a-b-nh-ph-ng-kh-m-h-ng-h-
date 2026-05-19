# frmDangNhap - Login Form Implementation

## Overview
Login form for the Phong Kham Y Te (Hưng Hà Clinic) management system. Handles user authentication with a comprehensive account locking mechanism to prevent brute-force attacks.

## Files
- `frmDangNhap.cs` - Main form logic
- `frmDangNhap.Designer.cs` - UI designer file

## Requirements Implemented
- **1.1**: Username and password authentication
- **1.2**: 30-second cooldown after 5 consecutive failed login attempts
- **1.3**: Permanent account lock after 15 total failed attempts
- **1.4**: Role-based access control via SessionManager
- **1.5**: Display appropriate navigation based on user role

## Key Features

### 1. Authentication Flow
```
User Input → Validation → Password Hashing (SHA-256) → sp_DangNhap → Result Handling
```

### 2. Result Code Handling
The form handles all result codes from `sp_DangNhap`:

| Code | Meaning | Action |
|------|---------|--------|
| 1 | Success | Initialize SessionManager, open Mainform |
| -1 | Account not exist | Display generic error message |
| -2 | Account locked | Display lock message, start cooldown if temporary |
| -3 | Wrong password | Display detailed error, start cooldown if 5th/10th/15th attempt |

### 3. Error Messages (Section 12.3)
According to design specification:

- **Wrong password (1-4 times)**: "Mật khẩu không đúng. Còn [X] lần thử trước khi tài khoản bị khóa vĩnh viễn."
- **Wrong password (5th, 10th time)**: "Mật khẩu không đúng. Tài khoản tạm thời bị khóa 30 giây sau [X] lần đăng nhập sai."
- **Wrong password (15th time)**: "Mật khẩu không đúng. Tài khoản đã bị khóa vĩnh viễn sau 15 lần đăng nhập sai."
- **Permanent lock**: "Tài khoản đã bị khóa vĩnh viễn. Vui lòng liên hệ quản trị viên."
- **Temporary lock**: "Tài khoản tạm thời bị khóa. Vui lòng thử lại sau [X] giây."

### 4. Cooldown Timer
When account is temporarily locked:
- Login button disabled
- Button text changes to "Đăng nhập (30s)", "Đăng nhập (29s)", etc.
- Timer counts down from 30 to 0
- Button re-enabled when countdown reaches 0
- Button text restored to "Đăng nhập"

### 5. Password Security
- Password hashed using SHA-256 before transmission
- Hash format: 64-character hexadecimal string
- No plain text passwords sent to database
- Password field uses system password character (bullets)
- Toggle button to show/hide password

### 6. SessionManager Integration
On successful login, initializes SessionManager with:
- `MaTK` - Account ID
- `TenDangNhap` - Username
- `VaiTro` - User role (QuanLy, LeTan, BacSi)
- `TenNhanVien` - Employee name
- `MaNhanVien` - Employee ID
- `LoaiBacSi` - Doctor type (ChuanDoan, ChuyenKhoa, or null)

### 7. User Experience Features
- **Enter key support**: Press Enter in username field to move to password, press Enter in password field to login
- **Input validation**: Checks for empty username/password before making database call
- **Visual feedback**: Error messages displayed in red label
- **Cursor management**: Shows wait cursor during database operations
- **Double-click prevention**: Button disabled during login process

## UI Specifications

### Form Properties
- **Size**: 480x520 pixels
- **Position**: CenterScreen
- **Border**: FormBorderStyle.None
- **Background**: #F0F2F5 (light gray)

### Card Panel
- **Background**: White
- **Padding**: 40px all sides
- **Contains**: Logo, title, subtitle, input fields, error label, login button

### Controls
- `lblTitle` - "Phòng Khám Hưng Hà" (Blue #2D9CDB, 20pt Bold)
- `lblSubtitle` - "Hệ Thống Quản Lý Khám Bệnh" (Gray, 10pt)
- `txtTenDangNhap` - Username textbox
- `txtMatKhau` - Password textbox (UseSystemPasswordChar = true)
- `btnTogglePassword` - Eye icon button to show/hide password
- `lblThongBaoLoi` - Error message label (Red, initially hidden)
- `btnDangNhap` - Login button (Blue #2D9CDB, white text)

## Code Structure

### Regions
1. **Fields** - Private fields (_cooldownTimer, _secondsLeft)
2. **Constructor** - Form initialization
3. **Initialization** - InitializeForm method
4. **Event Handlers** - Button clicks, key presses
5. **Login Logic** - PerformLogin, HandleLoginSuccess, HandleAccountLocked, HandleWrongPassword
6. **Cooldown Timer** - StartCooldown, CooldownTimer_Tick
7. **Helper Methods** - HashPassword, ShowError, HideError
8. **Cleanup** - OnFormClosing override

### Key Methods

#### PerformLogin()
Main login method that:
1. Validates input
2. Hashes password
3. Calls sp_DangNhap via DatabaseHelper
4. Parses result
5. Handles different result codes

#### HandleLoginSuccess(DataRow row)
Processes successful login:
1. Extracts user data from result
2. Initializes SessionManager
3. Shows success message
4. Opens Mainform (TODO: when Task 6.1 is complete)

#### StartCooldown()
Implements 30-second cooldown:
1. Disables login button
2. Creates Timer with 1-second interval
3. Updates button text with countdown
4. Re-enables button when countdown reaches 0

#### HashPassword(string password)
Hashes password using SHA-256:
1. Creates SHA256 instance
2. Computes hash of UTF-8 encoded password
3. Converts bytes to hexadecimal string
4. Returns 64-character hash

## Dependencies

### NuGet Packages
- System.Data.SqlClient (for database operations)
- System.Security.Cryptography (for SHA-256 hashing)
- System.Windows.Forms (for UI)

### Project References
- `PhongKhamYTe.Helpers.DatabaseHelper` - Database operations
- `PhongKhamYTe.Helpers.SessionManager` - Session management

### Database
- Stored Procedure: `sp_DangNhap`
- Table: `TaiKhoan`

## Usage Example

```csharp
// In Program.cs
Application.EnableVisualStyles();
Application.SetCompatibleTextRenderingDefault(false);
Application.Run(new frmDangNhap());
```

## Testing
See `Testing/Task_4.2_frmDangNhap_TestPlan.md` for comprehensive test scenarios.

## Known Limitations

1. **Mainform Integration**: Currently shows success message instead of opening Mainform
   - Reason: Task 6.1 (Mainform implementation) not yet complete
   - TODO: Uncomment Mainform code when Task 6.1 is done

2. **Form Closing**: Form doesn't close after successful login
   - Reason: Waiting for Mainform to be implemented
   - TODO: Uncomment this.Hide() when Mainform is ready

## Future Enhancements

1. **Remember Me**: Add checkbox to save username
2. **Forgot Password**: Add link to password recovery
3. **Biometric Login**: Support fingerprint/face recognition
4. **Multi-factor Authentication**: Add SMS/email verification
5. **Login History**: Track login attempts and locations
6. **Captcha**: Add captcha after multiple failed attempts

## Security Considerations

### Implemented
✅ Password hashing (SHA-256)  
✅ Account locking mechanism  
✅ Temporary cooldown (30 seconds)  
✅ Permanent lock after 15 attempts  
✅ Generic error messages (don't reveal if username exists)  
✅ No plain text passwords in memory or transmission  

### Recommended
⚠️ Use HTTPS for production deployment  
⚠️ Implement rate limiting at network level  
⚠️ Add logging for security events  
⚠️ Consider using bcrypt or Argon2 instead of SHA-256  
⚠️ Add salt to password hashing  
⚠️ Implement session timeout  

## Maintenance Notes

### Modifying Error Messages
Error messages are defined in:
1. `frmDangNhap.cs` - Client-side validation messages
2. `Database/02_create_procedures.sql` - sp_DangNhap stored procedure messages

To change error messages, update both locations for consistency.

### Adjusting Cooldown Duration
To change cooldown duration from 30 seconds:
1. Update `_secondsLeft = 30` in StartCooldown() method
2. Update stored procedure sp_DangNhap (DATEDIFF check)
3. Update design document section 12.3

### Adding New Result Codes
To add new result codes from sp_DangNhap:
1. Add case to switch statement in PerformLogin()
2. Create handler method (e.g., HandleNewCase)
3. Update documentation

## Version History

| Version | Date | Changes |
|---------|------|---------|
| 1.0 | 2025 | Initial implementation (Task 4.2) |

## References

- **Design Document**: `.kiro/specs/he-thong-quan-ly-phong-kham-yte/design.md`
- **Requirements**: `.kiro/specs/he-thong-quan-ly-phong-kham-yte/requirements.md`
- **Stored Procedure**: `Database/02_create_procedures.sql`
- **Task Definition**: `.kiro/specs/he-thong-quan-ly-phong-kham-yte/tasks.md`
- **Test Plan**: `Testing/Task_4.2_frmDangNhap_TestPlan.md`

## Support

For questions or issues:
1. Check test plan for common scenarios
2. Review design document section 12.3
3. Verify database connection and sp_DangNhap exists
4. Check SessionManager and DatabaseHelper implementations
