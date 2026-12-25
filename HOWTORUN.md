# Hướng dẫn chạy BankQueueSimulation

## 1. Cài đặt cần có

- **.NET 8 SDK**: tải tại https://dotnet.microsoft.com/download/dotnet/8.0
- Kiểm tra đã cài đúng chưa (phải có một dòng bắt đầu bằng `8.`):

```bash
dotnet --list-sdks
```

## 2. Lấy mã nguồn

```bash
git clone https://github.com/datbui0977-arch/OOP-CK.git
cd OOP-CK
```

Mọi lệnh bên dưới đều gõ ở **thư mục gốc của repo** (chỗ có file `BankQueueSimulation.sln`).

## 3. Build và chạy kiểm thử

```bash
dotnet build
dotnet test
```

Kết quả đúng: `Build succeeded` và `Passed: 29, Failed: 0`.

## 4. Chạy chương trình

Trên Windows, nên đổi bảng mã terminal sang UTF-8 trước để hiển thị đúng tiếng Việt và các ký hiệu λ, μ, ρ:

```bash
chcp 65001
```

Sau đó chạy:

```bash
dotnet run --project src/BankQueueSimulation
```

Hoặc trên Windows, chỉ cần chạy `run.bat` (nhấp đúp, hoặc gõ `.\run.bat` trong PowerShell). File này tự đổi bảng mã sang UTF-8 rồi chạy ở chế độ Release.

## 5. Dùng thử nhanh

1. Chọn vai trò: `1` là Chuyên viên phân tích (đủ 8 chức năng), `2` là Quản lý phòng giao dịch.
2. Chọn mục **Nạp kịch bản**, rồi chọn một file trong `config/scenarios/`:
   - `normal-hours.json`: giờ thường
   - `peak-hours.json`: giờ cao điểm
   - `invalid-segments.json`: kịch bản lỗi, dùng để thử thông báo lỗi
3. Chạy các chức năng trong menu: mô phỏng (UC-01), kiểm chứng Erlang C (UC-02), tìm số quầy tối thiểu (UC-03), khảo sát độ nhạy theo λ (UC-04; nhập λ_min, λ_max, bước Δλ), xem nhật ký/SLA (UC-07), xuất CSV (UC-08).
4. Nhập `0` để quay lại chọn vai trò, nhập `0` thêm lần nữa để thoát.

Báo cáo CSV được ghi vào thư mục `output/`, nằm cạnh file chạy (khi dùng `dotnet run` là `src/BankQueueSimulation/bin/<Debug|Release>/net8.0/output/`).

## 6. Đóng gói thành file .exe (không bắt buộc)

```bash
.\publish.bat
```

Lệnh này chạy test trước, sau đó tạo `dist/BankQueueSimulation.exe` kèm thư mục `dist/config/`. Chép cả thư mục `dist/` sang một máy Windows khác là chạy được, máy đó không cần cài .NET.

Cách gõ lệnh trực tiếp, không qua file .bat:

```bash
dotnet publish src/BankQueueSimulation -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -o dist
```

## 7. Lỗi thường gặp

| Hiện tượng | Cách xử lý |
|---|---|
| `dotnet` không được nhận dạng | Chưa cài .NET 8 SDK, hoặc cần mở lại terminal sau khi cài |
| `NETSDK1045: does not support targeting .NET 8.0` | Máy đang có SDK cũ hơn, cần cài .NET 8 SDK |
| Chữ tiếng Việt, λ, μ hiển thị thành dấu `?` | Chạy `chcp 65001` trước, hoặc dùng `run.bat` |
| `MSB1011: more than one project or solution file` | Đang đứng sai thư mục; `cd` về thư mục gốc repo |
| Báo không có kịch bản trong `config/scenarios` | Build lại (`dotnet build`); các file JSON được chép ra cạnh file chạy lúc build |
