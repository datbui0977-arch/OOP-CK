# Kiến trúc Hệ thống (System Architecture)

> **Tài liệu đối chiếu:** `docs/01-spec.md`

---

# 1. Kiến trúc phân tầng và quy tắc phụ thuộc

## 1.1. Mô hình tổng thể

Hệ thống `BankQueueSimulation` áp dụng **kiến trúc phân tầng (Layered Architecture)** gồm 4 tầng (`Presentation`, `Application`, `Domain`, `Persistence`) và một điểm khởi tạo trung tâm (`Program.cs` — Composition Root). Trong đó, nguyên lý **đảo ngược phụ thuộc (DIP)** được áp dụng tại ranh giới tầng lưu trữ giữa `Application` và `Persistence`.

> Sơ đồ: `docs/diagrams/02-architecture.puml`

## 1.2. Trách nhiệm từng thành phần

| Thành phần                                       | Trách nhiệm chính                                                                                                                                                                                                                                                                                                                   |
| :----------------------------------------------- | :---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| **`Program.cs`** *(Composition Root)*            | Điểm vào duy nhất của chương trình. Khởi tạo các lớp cụ thể, lắp ráp phụ thuộc qua constructor và khởi chạy giao diện.                                                                                                                                                                                                              |
| **`Presentation`** *(Tầng giao diện)*            | Tiếp nhận thao tác người dùng theo từng vai trò (`Operations Analyst`, `Branch Manager`), hiển thị kết quả và bắt lỗi tập trung. Không chứa logic tính toán $M/M/c$ hay đọc/ghi tệp trực tiếp.                                                                                                                                      |
| **`Application`** *(Tầng nghiệp vụ & điều phối)* | Chia làm hai module độc lập, liên kết qua các `interface` tại `Contracts/`: (1) `Simulation` thực thi mô phỏng DES và giải tích Erlang-C (`UC-01`–`UC-04`, `BR-01`–`BR-04`); (2) `Coordination` thực thi điều phối phiên, kiểm tra phân quyền, kiểm tra kịch bản, khởi tạo thực thể và giám sát (`UC-05`–`UC-08`, `BR-05`–`BR-08`). |
| **`Domain`** *(Tầng thực thể lõi)*               | Chứa các thực thể nghiệp vụ (khách hàng, phân khúc, quầy, loại quầy, hàng đợi, phiếu số, bản ghi giao dịch, biến cố rời rạc, vai trò), các gói dữ liệu vào/ra và hệ thống ngoại lệ miền nghiệp vụ.                                                                                                                                  |
| **`Persistence`** *(Tầng lưu trữ)*               | Đọc tệp cấu hình kịch bản (JSON) và xuất báo cáo/nhật ký (CSV) theo đường dẫn tương đối của thư mục chứa tệp thực thi (lớp `AppPaths`). Cài đặt các `interface` lưu trữ của `Application` và không chứa quy tắc kiểm tra nghiệp vụ.                                                                                                                                           |

## 1.3. Quy tắc phụ thuộc

1. **`Domain` không phụ thuộc ra ngoài:** Không tham chiếu tới `Application`, `Presentation`, `Persistence` hay thư viện đọc/ghi tệp, JSON, giao diện.
2. **`Application` chỉ phụ thuộc vào `Domain`:** Mọi thao tác đọc/ghi tệp phải đi qua `interface` định nghĩa tại `Application/Contracts/`.
3. **Đảo ngược phụ thuộc (DIP) tại ranh giới tầng lưu trữ:** Cả `Presentation` và `Persistence` đều phụ thuộc hướng vào trong (`Application` và `Domain`). `Persistence` cài đặt các `interface` lưu trữ do `Application` định nghĩa, cho phép thay đổi nguồn hoặc định dạng tệp mà không sửa tầng nghiệp vụ.
4. **Tách độc lập hai module nghiệp vụ:** `Simulation` và `Coordination` không khởi tạo trực tiếp lớp cụ thể của nhau; hai bên chỉ gọi nhau qua `interface` và được lắp ráp duy nhất tại `Program.cs`.

# 2. Các giao diện (`interface`) ghép nối

Các module giao tiếp với nhau qua 6 nhóm `interface` đặt tại `Application/Contracts/` (chữ ký phương thức chi tiết khai báo trực tiếp trong mã nguồn):

| Giao diện (`interface`)                | Chiều gọi                          | Vai trò                                                                                                                                                                                                        |
| :------------------------------------- | :--------------------------------- | :------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| `ISimulationRunner`                    | `Coordination` $\to$ `Simulation`  | Cổng gọi 4 chức năng lõi (`UC-01`–`UC-04`). `BR-01`: UC-01, UC-02 từ chối kịch bản có $\rho \ge 1$; UC-03 bắt đầu dò từ $\lfloor\lambda/\mu\rfloor + 1$ quầy nên luôn ổn định; UC-04 đánh dấu mức $\lambda$ có $\rho \ge 1$ là "không ổn định" và bỏ qua. |
| `ICustomerFactory`, `ICounterFactory`  | `Simulation` $\to$ `Coordination`  | Khởi tạo khách hàng theo tỷ lệ phân khúc $p_i$ và danh sách $c$ quầy theo cơ cấu $c_j$; chỉ gắn thông tin quan sát (nhãn, ngưỡng SLA, ngưỡng cảnh báo tải), không làm thay đổi tốc độ phục vụ $\mu$ (`BR-02`). |
| `IDistribution`                        | Nội bộ `Simulation`                | Tách cơ chế sinh khoảng thời gian ngẫu nhiên khỏi vòng lặp DES; mặc định dùng phân phối mũ cho $M/M/c$ và cho phép đổi phân phối khác mà không sửa lõi mô phỏng.                                               |
| `ISimulationObserver`                  | `Simulation` $\to$ `Coordination`  | Nhận thông báo sự kiện ở chế độ chỉ đọc để ghi nhật ký, và nhận kết quả chốt phiên (thời gian chờ từng lượt, hệ số tải từng quầy $\bar{\rho}_k$) để thống kê SLA (`BR-06`) và cảnh báo quá tải (`BR-07`).      |
| `IWarningProvider`                     | `Coordination` (nội bộ)            | Gom cảnh báo từ nhiều nguồn (SLA, quá tải quầy, hàng chờ dài) cho màn hình giám sát (`UC-07`) và báo cáo (`UC-08`) mà bộ điều khiển không cần biết lớp observer cụ thể; thêm nguồn cảnh báo mới chỉ cần thêm lớp và đăng ký tại `Program.cs`. |
| `IConfigRepository`, `IReportExporter` | `Coordination` $\to$ `Persistence` | Tách việc đọc kịch bản (`UC-05`) và xuất báo cáo/nhật ký (`UC-08`) khỏi tầng nghiệp vụ và giao diện; `IReportExporter` không gắn cứng với một định dạng tệp cụ thể.                                            |

*Note:* Các thành phần cài đặt `ISimulationRunner`, `ICustomerFactory`, `ICounterFactory` và `IDistribution` không lưu trạng thái kịch bản (*stateless*); dữ liệu kịch bản và tham số được truyền theo từng lần gọi để tái sử dụng qua nhiều kịch bản liên tiếp mà không cần khởi tạo lại hệ thống.

# 3. Luồng dữ liệu theo chức năng

Dữ liệu đi qua hệ thống theo các nhánh độc lập tùy vào chức năng người dùng chọn.

> Sơ đồ: `docs/diagrams/08-dataflow.puml`

Mô tả:
- **Thiết lập vai trò và nạp kịch bản (`UC-06`, `UC-05`):** `Presentation` chuyển vai trò tác nhân vào bộ điều phối để áp dụng phân quyền (`BR-08`). Bộ điều phối đọc tệp cấu hình qua `IConfigRepository` (`Persistence`), sau đó kiểm tra tính toàn vẹn của phân khúc khách và cơ cấu quầy (`BR-05`) trước khi lưu làm kịch bản hiện hành.
- **Mô phỏng một phiên và giám sát (`UC-01`, `UC-07`):** Bộ điều phối gọi `ISimulationRunner`. Lõi DES kiểm tra `BR-01`, dựng quầy qua `ICounterFactory`, sinh khách và thời gian qua `ICustomerFactory` và `IDistribution`, chạy vòng lặp FIFO (`BR-02`, `BR-03`) tới mốc cắt biên $T$ (`BR-04`), đồng thời gửi thông báo chỉ đọc sang các `ISimulationObserver` để ghi nhật ký, thống kê SLA (`BR-06`) và cảnh báo quá tải (`BR-07`).
- **Đối chiếu giải tích qua $R$ phiên (`UC-02`):** Bộ điều phối (chỉ `Operations Analyst`) gọi `ISimulationRunner` chạy lặp $R$ phiên DES độc lập *(tạm tắt ghi nhật ký từng sự kiện)* kết hợp tính bộ chỉ số Erlang-C để lập bảng sai số tương đối.
- **Định biên và độ nhạy (`UC-03`, `UC-04`):** Khối Erlang-C tìm số quầy tối thiểu $c_{\min}$ hoặc tính $W_q$ lý thuyết cho từng mức $\lambda$ (mức có $\rho \ge 1$ bị đánh dấu không ổn định, `BR-01`). Sau đó lõi DES chạy thêm một phiên đối chiếu (với $c_{\min}$ quầy, hoặc với từng mức $\lambda$ ổn định) ở chế độ tắt Observer, để người dùng so mô phỏng với lý thuyết.
- **Hiển thị và xuất tệp (`UC-08`):** Kết quả trả ngược từ `Application` lên `Presentation` để hiển thị; khi người dùng yêu cầu xuất tệp, bộ điều phối chuyển dữ liệu sang `IReportExporter` (`Persistence`) để ghi ra thư mục `output/`.

# 4. Cấu trúc thư mục khái quát

Cấu trúc thư mục ánh xạ trực tiếp 4 tầng kiến trúc và tách riêng mã nguồn, dữ liệu cấu hình, tài liệu và kiểm thử:

```text
BankQueueSimulation/
├── docs/                        # Đặc tả, kiến trúc và sơ đồ hệ thống
│   └── diagrams/                # Các tệp sơ đồ PlantUML (.puml)
├── config/                      # Tệp kịch bản cấu hình ngoài (JSON)
├── output/                      # Sinh ra cạnh tệp thực thi khi chạy (bin/... hoặc dist/), không commit
├── src/
│   └── BankQueueSimulation/
│       ├── Program.cs           # Composition Root (khởi tạo và lắp ráp phụ thuộc)
│       ├── Domain/              # Thực thể lõi, gói dữ liệu vào/ra và ngoại lệ
│       │   ├── Customers/       # Khách hàng và phân khúc SLA
│       │   ├── Counters/        # Quầy phục vụ và loại quầy cảnh báo tải
│       │   ├── Roles/           # Vai trò tác nhân và phân quyền
│       │   ├── Events/          # Biến cố rời rạc DES
│       │   ├── QueueRecords/    # Hàng đợi FIFO, phiếu số, bản ghi giao dịch
│       │   ├── Models/          # Dữ liệu kịch bản và gói kết quả thí nghiệm
│       │   └── Exceptions/      # Ngoại lệ miền nghiệp vụ
│       ├── Application/         # Tầng nghiệp vụ và điều phối
│       │   ├── Contracts/       # Các interface ghép nối module và lưu trữ
│       │   ├── Simulation/      # Lõi DES, giải tích Erlang-C, định biên, độ nhạy, phân phối
│       │   └── Coordination/    # Điều phối phiên, kiểm tra BR-05, Factory, Observer
│       ├── Persistence/         # Đọc tệp kịch bản và xuất tệp báo cáo/nhật ký
│       └── Presentation/        # Giao diện tương tác theo vai trò
└── tests/                       # Mã kiểm thử tự động
```

