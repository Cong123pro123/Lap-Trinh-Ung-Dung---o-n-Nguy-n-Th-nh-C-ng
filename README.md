<<<<<<< HEAD
# Mini-SuperMarket-hotensinhvien

Bài thực hành Buổi 1 - Lập trình Ứng dụng .NET Core: hệ thống quản lý siêu thị mini
(Backend Web API + WinForms Client).

- Họ tên sinh viên: ...................
- MSSV: ...................
- Lớp: ...................

## Cấu trúc Solution

| Project | Mô tả |
|---|---|
| `MiniSupermarket.API` | ASP.NET Core Web API (.NET 8), dữ liệu lưu In-Memory, có Swagger |
| `MiniSupermarket.WinForms` | Windows Forms (.NET 8) gọi API bằng `HttpClient` |

## Chức năng

- **Nhóm hàng (Categories)**: xem danh sách, thêm, sửa, xóa, tìm theo tên.
- **Khách hàng (Customers)**: xem danh sách, thêm, sửa, xóa, tìm theo tên hoặc số điện thoại, báo lỗi 409 khi trùng số điện thoại.

## Endpoint

| Method | URL | Ý nghĩa |
|---|---|---|
| GET | `/api/categories` | Lấy danh sách |
| GET | `/api/categories/{id}` | Lấy theo ID |
| GET | `/api/categories/search?keyword=` | Tìm kiếm |
| POST | `/api/categories` | Thêm mới |
| PUT | `/api/categories/{id}` | Cập nhật |
| DELETE | `/api/categories/{id}` | Xóa |
| GET/POST/PUT/DELETE | `/api/customers...` | Tương tự cho khách hàng |

## Cách chạy

1. Mở `Mini-SuperMarket-hotensinhvien.sln` bằng Visual Studio 2022.
2. Chạy project **MiniSupermarket.API** (profile `https`) -> Swagger mở tại `https://localhost:7123/swagger`.
3. Giữ API chạy, rồi chạy project **MiniSupermarket.WinForms** (chuột phải -> Debug -> Start New Instance).
   Hoặc: Solution -> Properties -> Multiple startup projects, chọn Start cho cả hai.
4. Nếu API chạy port khác 7123 thì sửa `BaseAddress` trong `FormCategoryManagement.cs` và `FormCustomerManagement.cs`.

## Ghi chú

- Dữ liệu lưu trên RAM nên tắt API là mất dữ liệu thêm/sửa/xóa (đúng yêu cầu buổi 1, buổi sau mới dùng SQL Server + EF Core).
- `System.Net.Http.Json` đã tích hợp sẵn trong .NET 8 nên không cần cài thêm NuGet.

## Hình ảnh minh họa


### Swagger

1  GET /api/Categories	![alt text](<Screenshot 2026-11-28 103745.png>)
2	GET /api/Categories/{id}	![alt text](<Screenshot 2026-11-28 103850.png>)
3	GET /api/Categories/search	![alt text](<Screenshot 2026-11-28 103932.png>)
4	POST /api/Categories![alt text](<Screenshot 2026-11-28 104027.png>)
5	PUT /api/Categories/{id}	![alt text](<Screenshot 2026-11-28 104146.png>)
6	DELETE /api/Categories/{id}	![alt text](<Screenshot 2026-11-28 104211.png>)
7	GET /api/Categories	![alt text](<Screenshot 2026-11-28 104330.png>)
8	GET /api/Customers	![alt text](<Screenshot 2026-11-28 104353.png>)
9	GET /api/Customers/search	![alt text](<Screenshot 2026-11-28 104435.png>)
10	POST /api/Customers	![alt text](<Screenshot 2026-11-28 104529.png>)
11	POST /api/Customers ![alt text](<Screenshot 2026-11-28 104656.png>)
12	PUT /api/Customers/{id}	![alt text](<Screenshot 2026-11-28 104837.png>)
13	DELETE /api/Customers/{id}	![alt text](<Screenshot 2026-11-28 104853.png>)
### WinForms - Nhóm hàng
Tìm kiếm: ![alt text](<Screenshot 2026-11-28 105307.png>)
Xóa: ![alt text](<Screenshot 2026-11-28 105242.png>)
Sửa: ![alt text](<Screenshot 2026-11-28 105222.png>)
Thêm: ![alt text](<Screenshot 2026-11-28 105154.png>)
Quản lý Nhóm hàng: ![alt text](<Screenshot 2026-11-28 105114.png>)
### WinForms - Khách hàng
 Quản lý Khách hàng ![alt text](image.png)
Thêm: ![alt text](image-1.png)
Sửa: ![alt text](image-2.png)
Xóa: ![alt text](image-3.png)
Tìm theo tên: ![alt text](image-4.png)
Ca bắt buộc trùng SĐT: ![alt text](image-5.png)


=======
# Lap-Trinh-Ung-Dung---o-n-Nguy-n-Th-nh-C-ng
>>>>>>> 09b5b207d7aa83ed9b25ebb18ef154094027df3c
