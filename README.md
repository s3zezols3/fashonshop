# FashionEyewearStore (VÉRA OPTICS)

Website bán kính thời trang ASP.NET Core MVC + Entity Framework Core + SQL Server.

## Hướng dẫn chạy dự án

1. Giải nén thư mục `FashionEyewearStore`.
2. Mở terminal tại thư mục `FashionEyewearStore` và chạy:
```bash
dotnet restore
dotnet ef migrations add InitialCreate
dotnet ef database update
dotnet run
```
3. Mở trình duyệt theo địa chỉ hiển thị trên terminal (ví dụ `http://localhost:5000`).
