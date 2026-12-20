# BankQueueSimulation — Mô phỏng hàng đợi M/M/c tại bộ phận CSKH ngân hàng

Bài tập lớn Lập trình hướng đối tượng (C#, .NET 8) — nhóm 2 người.
Chủ đề: *Khoa học tính toán — Mô phỏng hệ thống hàng đợi (Queueing System M/M/c)*, với các lớp cốt lõi
`Customer`, `ServiceCounter`, `ArrivalGenerator`, `SimulationClock`, `DiscreteEvent`.

## 1. Bài toán

Một phòng giao dịch có **c quầy** phục vụ chung **một hàng chờ** (máy bấm số). Khách đến ngẫu nhiên với tốc độ
**λ** khách/phút (dòng Poisson), mỗi quầy phục vụ với tốc độ **μ** khách/phút (thời gian phục vụ phân phối mũ).
Quản lý cần biết: khách chờ bao lâu, hàng dài bao nhiêu, quầy bận bao nhiêu phần trăm, và **cần mở tối thiểu
bao nhiêu quầy** để thời gian chờ trung bình không quá X phút.

Chương trình mô phỏng sự kiện rời rạc một phiên [0, T], so kết quả với công thức Erlang C, tìm c tối thiểu,
khảo sát độ nhạy theo λ, theo dõi SLA theo phân khúc khách (Phổ thông / VIP / SME) và cảnh báo quầy quá tải.

Giả thiết M/M/c/∞/FIFO: một hàng chung, phục vụ theo thứ tự lấy số, mọi quầy cùng μ, không ai bỏ về,
phân khúc khách và loại quầy chỉ khác nhau về **ngưỡng giám sát** (SLA, ngưỡng tải), không khác tốc độ phục vụ.

## 2. Chạy chương trình

Yêu cầu: .NET 8 SDK (`dotnet --list-sdks` phải có dòng 8.x).

```bash
dotnet build
dotnet test                                   # 29 kiểm thử
dotnet run --project src/BankQueueSimulation  # hoặc chạy run.bat
```

Đóng gói thành **một file thực thi**: chạy `publish.bat` → `dist/BankQueueSimulation.exe` kèm thư mục
`dist/config/scenarios/`. Mọi đường dẫn đều tương đối với file thực thi (lớp `AppPaths`), nên chép cả thư mục
`dist/` sang máy khác là chạy được. Báo cáo CSV được ghi vào `output/` cạnh file thực thi.

Kịch bản mẫu (`config/scenarios/`):

| File | λ | μ | c | T | Ghi chú |
|---|---|---|---|---|---|
| `normal-hours.json` | 1,0 | 0,25 | 5 | 480 | Giờ thường, ρ = 0,8, W_q lý thuyết = 2,2165 phút |
| `peak-hours.json` | 1,6 | 0,25 | 8 | 120 | Giờ cao điểm, VIP 30%, W_q = 1,1441 phút |
| `invalid-segments.json` | 1,0 | 0,25 | 5 | 480 | Cố ý sai: Σp_i = 0,9 và Σc_j = 4 ≠ c — minh họa BR-05 |

## 3. Cấu trúc project

```
BankQueueSimulation.sln
config/scenarios/*.json            dữ liệu mẫu (đọc bằng đường dẫn tương đối)
docs/01-spec.md, 02-architecture.md đặc tả yêu cầu và kiến trúc
docs/diagrams/*.puml               8 sơ đồ PlantUML
src/BankQueueSimulation/
  Program.cs                       Composition Root: lắp ráp mọi lớp cụ thể
  Domain/                          lõi nghiệp vụ, không phụ thuộc tầng nào
    Customers/ Counters/ QueueRecords/ Events/ Roles/ Models/ Exceptions/
  Application/
    Contracts/                     interface dùng chung — điểm ghép 2 thành viên
    Simulation/        (TV1)       bộ máy mô phỏng, Erlang C, kiểm chứng, định biên, độ nhạy
    Coordination/      (TV2)       bộ điều khiển, kiểm tra kịch bản, nhà máy, observer
  Persistence/         (TV2)       đọc JSON, ghi CSV, đường dẫn tương đối
  Presentation/        (TV2)       menu console tách theo vai trò
tests/BankQueueSimulation.Tests/   xUnit: Tv1/ (14 test), Tv2/ (15 test), TestDoubles/
```

Phụ thuộc chỉ hướng vào trong: Presentation → Application → Domain; Persistence → Application.Contracts + Domain.
Domain không `using` tầng nào khác.

## 4. Ca sử dụng và phân quyền

| UC | Tên | Hàm điều khiển (`SimulationController`) | Chuyên viên | Quản lý | Phụ trách |
|---|---|---|---|---|---|
| UC-01 | Chạy một phiên mô phỏng | `RunSimulation()` | ✓ | ✓ | TV1 |
| UC-02 | Kiểm chứng với Erlang C | `RunValidation()` | ✓ | ✗ | TV1 |
| UC-03 | Tìm số quầy tối thiểu | `FindMinimumCounters()` | ✓ | ✓ | TV1 |
| UC-04 | Khảo sát độ nhạy theo λ | `RunSensitivity(λ_min, λ_max, Δλ)` | ✓ | ✗ | TV1 |
| UC-05 | Nạp & kiểm tra kịch bản | `ListScenarios()`, `LoadScenario()`, `OverrideParameters()`* | ✓ | ✓ (*không) | TV2 |
| UC-06 | Điều phối theo vai trò | `SelectRole()` + kiểm tra quyền ở mọi hàm | ✓ | ✓ | TV2 |
| UC-07 | Giám sát nhật ký, SLA, quá tải | `GetMonitoringSummary()` | ✓ | ✓ | TV2 |
| UC-08 | Xuất báo cáo CSV | `ExportReport()` | ✓ | ✓ | TV2 |

Giao diện tách theo tác nhân: `AnalystMenuView` (8 mục) và `ManagerMenuView` (5 mục, không có UC-02, UC-04,
sửa tham số). Bộ điều khiển vẫn kiểm tra quyền lần nữa (phòng thủ hai lớp).

## 5. Quy tắc nghiệp vụ → nơi cài đặt

| BR | Nội dung | Lớp / phương thức |
|---|---|---|
| BR-01 | λ, μ, T > 0, c ≥ 1, hệ ổn định ρ = λ/(cμ) < 1 | `ErlangCCalculator.EnsureStable`, gọi trong `SimulationRunner` |
| BR-02 | Một hàng chung FIFO, mọi quầy cùng μ | `WaitingQueue` (Queue), một `IDistribution` phục vụ cho mọi quầy |
| BR-03 | Quầy rảnh gọi ngay người đầu hàng; mỗi quầy ≤ 1 khách | `SimulationEngine.TryStartNextFromQueue`, `ServiceCounter.StartService` |
| BR-04 | Dừng tại T; chốt tích phân tới T; khách đang phục vụ dở tính vào W̄q, không vào W̄ | `HandleEndOfSimulation`, `ServiceCounter.CloseAt`, `BuildMetrics` |
| BR-05 | Σp_i = 1, Σc_j = c, SLA > 0, 0 < ρ_warn < 1 | `ScenarioValidator.Validate`, constructor `CustomerSegment`, `CounterType` |
| BR-06 | Vi phạm SLA khi w_q > SLA_max của phân khúc | `CustomerSegment.IsSlaViolated`, `SlaMonitorObserver` |
| BR-07 | Cảnh báo khi ρ̄_k > ρ_warn của loại quầy | `CounterType.IsOverloaded`, `CounterLoadMonitorObserver` |
| BR-08 | Quản lý không chạy UC-02, UC-04, không sửa tham số thô | `UserRole.EnsureCanPerform`, `BranchManagerRole` |

## 6. Kế thừa, đa hình, mẫu thiết kế

- **DiscreteEvent** (abstract) → `ArrivalEvent`, `DepartureEvent`, `EndOfSimulationEvent`: mỗi sự kiện tự
  `Dispatch` tới đúng hàm của bộ máy (double dispatch qua `IEventHandler`), bộ máy không có `switch` theo loại.
  Thứ tự cùng thời điểm do `Priority` đa hình quyết định (Rời 0 < Đến 1 < Hết giờ 2).
- **UserRole** (abstract) → `OperationsAnalystRole`, `BranchManagerRole`: lớp con chỉ trả lời "được làm gì",
  việc từ chối viết một lần ở lớp cha. **RoleMenuView** (abstract) → `AnalystMenuView`, `ManagerMenuView`.
- Phân khúc khách và loại quầy là **dữ liệu** (`CustomerSegment`, `CounterType`), không phải lớp con của
  `Customer`/`ServiceCounter`: chúng không khác hành vi, tạo lớp con chỉ là "đa hình giả".

| Mẫu | Người phụ trách | Vai trò các lớp | Mở rộng đã làm trên code |
|---|---|---|---|
| Strategy | TV1 | Strategy `IDistribution`; Concrete `ExponentialDistribution`; Context `SimulationEngine`, `ArrivalGenerator` | `DeterministicDistribution` (M/D/c) — commit C21 |
| Factory Method | TV2 | Creator `ICustomerFactory`, `ICounterFactory`; Concrete `ScenarioCustomerFactory` (bánh xe quay theo p_i), `ScenarioCounterFactory` (mã GDV-01..); Client `SimulationEngine` | (dùng sẵn cho kịch bản giờ cao điểm) |
| Observer | TV2 (Subject của TV1) | Subject `SimulationEngine`; Observer `ISimulationObserver`; Concrete `EventLogObserver`, `SlaMonitorObserver`, `CounterLoadMonitorObserver` | `QueueLengthAlertObserver` — commit C22 |

Hai bản mở rộng chỉ thêm lớp mới và một dòng đăng ký ở `Program.cs`, không sửa bộ máy (nguyên lý đóng/mở).

## 7. Xử lý lỗi và cấu hình

- Phân cấp ngoại lệ riêng: `BankQueueException` (abstract) → `InvalidQueueingParameterException` (BR-01),
  `InvalidScenarioConfigException` (BR-05, file lỗi), `UnauthorizedRoleActionException` (BR-08).
- Bắt lỗi **tại một chỗ**: `RoleMenuView.Run` bắt lỗi nghiệp vụ, lỗi trạng thái, lỗi file và in thông báo thống nhất;
  `Program.Main` có lưới an toàn cuối cho lỗi ngoài dự kiến.
- Tham số nằm trong file cấu hình JSON, không viết cứng trong code.
- UC-03 và UC-04 tính thuần bằng Erlang C, không chạy mô phỏng. UC-04 quét λ trên [λ_min, λ_max] bước Δλ, trả về ρ, W_q, L_q;
  chỉ cần một điểm có ρ ≥ 1 là từ chối cả dải (BR-01, `InvalidQueueingParameterException`).

## 8. Kiểm thử (29 test, chia đều)

TV1 (14): đồng hồ, danh sách sự kiện, hàng chờ FIFO, phân phối mũ, Erlang C (3), bộ sinh khách, phiên tất định
tính tay, tái lập theo hạt giống, định biên, độ nhạy, kiểm chứng 30 phiên, phân phối cố định (mở rộng).
TV2 (15): phân khúc, loại quầy, quầy phục vụ, kiểm tra kịch bản (2), nhà máy khách, nhà máy quầy, vai trò,
bộ điều khiển (dùng `FakeSimulationRunner`), 3 observer, đọc JSON, ghi CSV, cảnh báo hàng chờ (mở rộng).

## 9. Sơ đồ

`docs/diagrams/`: 01 ca sử dụng, 02 kiến trúc, 03 lớp, 04 tuần tự UC-01 (TV1), 05 hoạt động UC-02 (TV1),
06 tuần tự UC-06/UC-05 (TV2), 07 tuần tự UC-07/UC-08 (TV2), 08 luồng dữ liệu theo chức năng.
Tài liệu đi kèm: `docs/01-spec.md` (đặc tả UC, BR) và `docs/02-architecture.md` (kiến trúc, interface, luồng dữ liệu). Xem trong VS Code bằng extension *PlantUML*
(jebbs.plantuml), đặt `plantuml.render` = `PlantUMLServer`, rồi Alt+D.

## 10. Phân công & Git

Nhánh `main` (bản nộp) ← `develop` ← `feature/tv1-*`, `feature/tv2-*`. 24 commit: 12 của TV1, 12 của TV2,
mỗi commit build được và chạy test xanh. Chi tiết từng commit nằm trong tài liệu hướng dẫn commit của nhóm.
