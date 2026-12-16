*Project: Quản lý thư viện – SE104*

*Board: https://trello.com/invite/b/6ad87495ce46b1560de1d987/ATTI14995ed89f0dd178137465ad72f63f42FA9951FD/se104*

*Members:*
- 23521382 – Võ Minh Tài
## Sách Xanh – Phần mềm quản lý thư viện

Ứng dụng desktop C# Windows Forms (.NET 10), kiến trúc 3 lớp GUI – BUS – DAL kèm DTO, dữ liệu lưu trên Microsoft SQL Server.

### Cấu trúc thư mục

```
QuanLyThuVien.sln
src/
  QuanLyThuVien.DTO/   Đối tượng chuyển dữ liệu, mỗi bảng một lớp
  QuanLyThuVien.DAL/   DataProvider và các lớp truy xuất dữ liệu
  QuanLyThuVien.BUS/   Xử lý nghiệp vụ, kiểm tra quy định QĐ1–QĐ9
  QuanLyThuVien.GUI/   Các màn hình MH01–MH12 (SachXanh.exe)
tests/
  QuanLyThuVien.Tests/ Kiểm thử đơn vị và kiểm thử tích hợp với SQL Server
database/              Script tạo CSDL và dữ liệu khởi tạo
assets/logo/           Logo và bảng màu
```

### Yêu cầu

- .NET SDK 10
- SQL Server (Express trở lên), mặc định instance `.\SQLEXPRESS`
- Visual Studio 2026 nếu muốn mở designer

### Cài đặt cơ sở dữ liệu

```
sqlcmd -S .\SQLEXPRESS -E -C -i database/01_schema.sql
sqlcmd -S .\SQLEXPRESS -E -C -i database/02_seed.sql
```

Tài khoản khởi tạo: `admin` / `123456`.

### Build và chạy

```
dotnet build QuanLyThuVien.sln
dotnet run --project src/QuanLyThuVien.GUI
```

Chuỗi kết nối nằm trong `src/QuanLyThuVien.GUI/App.config` (tên `QLThuVien`); sửa `Server=` nếu dùng instance khác.

### Kiểm thử

```
dotnet test QuanLyThuVien.sln
```

Kiểm thử tích hợp tự tạo CSDL `QLThuVien_KiemThu` từ hai script trong `database/`. Đặt biến môi trường `QLTV_TEST_SERVER` nếu SQL Server không phải `.\SQLEXPRESS`.
