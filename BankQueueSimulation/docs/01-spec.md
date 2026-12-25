# Đặc tả Yêu cầu Hệ thống (System Requirements Specification)

# 1. Tổng quan & Mục tiêu
- **Tên hệ thống:** Hệ thống Mô phỏng Hàng đợi tại Bộ phận Chăm sóc Khách hàng (CSKH) của Phòng Giao dịch Ngân hàng.
- **Mục đích:** Xây dựng môi trường mô phỏng sự kiện rời rạc cô lập tái hiện hoạt động tiếp nhận và phục vụ khách hàng tại quầy CSKH, nhằm kiểm chứng thực nghiệm các chỉ số của mô hình hàng đợi chuẩn $M/M/c$ (Erlang-C), khảo sát định biên số lượng quầy và đánh giá độ nhạy hiệu năng theo lưu lượng khách đến.
- **Bài toán cốt lõi:**
  1. **Thu thập chỉ số thực nghiệm:** Mô phỏng quá trình xếp hàng trong một khoảng thời gian xác định để đo lường các đặc trưng vận hành (thời gian chờ trung bình trong hàng, độ dài hàng đợi trung bình, thời gian lưu hệ thống trung bình, số khách trung bình trong hệ thống, hệ số sử dụng quầy), thống kê tỷ lệ khách chờ vượt ngưỡng cam kết chất lượng (SLA) theo phân khúc và ghi nhận cảnh báo quá tải theo quầy.
  2. **Kiểm chứng với lý thuyết $M/M/c$:** Tính toán bộ chỉ số giải tích Erlang-C tương ứng và xác định sai số tương đối giữa kết quả mô phỏng với lý thuyết.
  3. **Khảo sát định biên quầy tối thiểu:** Xác định số lượng quầy tối thiểu cần mở để thời gian chờ trung bình lý thuyết không vượt quá ngưỡng mục tiêu cho trước.
  4. **Khảo sát độ nhạy lưu lượng khách đến:** Đánh giá sự biến thiên phi tuyến của các chỉ số hiệu năng khi tốc độ khách đến tăng dần trong miền ổn định.

# 2. Phạm vi & Ranh giới Thí nghiệm
Hệ thống đóng vai trò là một môi trường mô phỏng cô lập, giữ cố định bối cảnh theo mô hình chuẩn tắc **Kendall $M/M/c/\infty/\text{FIFO}$** để đảm bảo tính đối chiếu được với công thức giải tích.

| Trong phạm vi (In-Scope) | Ngoài phạm vi (Out-of-Scope) |
| :--- | :--- |
| Tái hiện luồng khách đến, xếp hàng chung FIFO và phục vụ tại hệ thống quầy của một bộ phận CSKH ngân hàng (đơn vị thời gian chuẩn: **phút**). | Các biến thể mở rộng ngoài chuẩn $M/M/c/\infty/\text{FIFO}$ (ưu tiên chen hàng, giới hạn sức chứa hàng chờ, khách bỏ hàng). |
| Thực thi trọn vẹn 4 bài toán đầu ra: mô phỏng thực nghiệm, đối chiếu sai số Erlang-C, xác định số quầy tối thiểu và khảo sát độ nhạy lưu lượng. | Mở rộng sang bài toán vận hành thực tế hoặc đa ngành (siêu thị, trạm thu phí, đa chi nhánh, lập lịch ca trực động). |
| Gắn nhãn phân khúc khách hàng (Phổ thông, VIP, SME) và loại quầy để phục vụ thống kê SLA và cảnh báo tải trong kết quả thí nghiệm. | Các phân khúc khách hàng có đãi ngộ thứ tự khác nhau; các phân khúc khách hoặc loại quầy có tốc độ phục vụ khác nhau. |
| Nạp kịch bản tham số từ tệp cấu hình ngoài (JSON) và xuất số liệu/nhật ký thí nghiệm (CSV) theo đường dẫn tương đối. | Hạ tầng phần mềm doanh nghiệp thực tế (kết nối Core Banking, cơ sở dữ liệu, dịch vụ mạng/API, quản lý tài khoản), giao diện web/di động phức tạp hoặc xử lý chuỗi thời gian trực tuyến. |

# 3. Tác nhân Hệ thống & Hợp đồng Đầu vào / Đầu ra

## 3.1. Hai Tác nhân sử dụng (System Actors)
1. **Chuyên viên Phân tích Vận hành (Operations Analyst):** Kiểm định mô hình và phân tích định lượng — thiết lập tham số đầu vào, chạy mô phỏng, đối chiếu sai số với lý thuyết Erlang-C, tìm số quầy tối thiểu, khảo sát độ nhạy lưu lượng khách đến và kiểm tra nhật ký sự kiện chi tiết.
2. **Quản lý Phòng giao dịch (Branch Manager):** Khảo sát hiệu quả vận hành theo kịch bản — nạp tệp kịch bản cấu hình sẵn (giờ thường, giờ cao điểm, tỷ lệ phân khúc khách, ngưỡng SLA), chạy mô phỏng, khảo sát định biên số quầy tối thiểu ($c_{\min}$), xem cảnh báo vi phạm SLA/quá tải và xuất báo cáo tổng hợp.

## 3.2. Hợp đồng Dữ liệu Đầu vào / Đầu ra

### Đầu vào (Input)
- **Lõi $M/M/c$:**

| Ký hiệu | Tên đại lượng | Đơn vị | Mô tả |
| :--- | :--- | :--- | :--- |
| $\lambda$ | Tốc độ khách đến trung bình | khách/phút | Tham số cường độ của dòng khách đến theo quá trình Poisson. |
| $\mu$ | Tốc độ phục vụ trung bình mỗi quầy | khách/phút/quầy | Nghịch đảo của thời gian phục vụ trung bình một khách tại một quầy. |
| $c$ | Tổng số lượng quầy phục vụ | quầy | Tổng số kênh phục vụ song song hoạt động đồng nhất trong phiên mô phỏng. |
| $T$ | Thời lượng mô phỏng | phút | Mốc thời gian kết thúc phiên thí nghiệm tính từ $t = 0$. |

- **Kịch bản:**

| Ký hiệu | Tên đại lượng | Đơn vị | Mô tả |
| :--- | :--- | :--- | :--- |
| $p_i$ | Tỷ lệ phân bố phân khúc khách $i$ | không thứ nguyên | Xác suất xuất hiện của từng phân khúc khách hàng ($\sum p_i = 1$). |
| $\text{SLA}_{\max, i}$ | Ngưỡng chờ cam kết của phân khúc $i$ | phút | Thời gian chờ tối đa cho phép trước khi bị tính là vi phạm SLA. |
| $c_j$ | Số lượng quầy thuộc loại $j$ | quầy | Phân bổ số lượng theo từng loại quầy phục vụ ($\sum c_j = c$). |
| $\rho_{\text{warn}, j}$ | Ngưỡng cảnh báo tải của loại quầy $j$ | không thứ nguyên | Mức hệ số sử dụng quầy dùng để phát cảnh báo vận hành. |

- **Bài toán định biên & khảo sát:**

| Ký hiệu | Tên đại lượng | Đơn vị | Mô tả |
| :--- | :--- | :--- | :--- |
| $X$ | Ngưỡng chờ trung bình mục tiêu | phút | Mức trần thời gian chờ trung bình dùng để xác định số quầy tối thiểu. |
| $R$ | Số phiên lặp mô phỏng độc lập | phiên | Số lần chạy lặp lại kịch bản để lấy trung bình thực nghiệm ổn định. |
| $\lambda_{\min}, \lambda_{\max}, \Delta\lambda$ | Dải quét và bước nhảy lưu lượng | khách/phút | Khoảng biến thiên tốc độ khách đến dùng cho khảo sát độ nhạy. |

### Đầu ra (Output)
- **Bảng chỉ số hiệu năng & đối chiếu lý thuyết:**

| Ký hiệu | Tên đại lượng | Đơn vị | Mô tả |
| :--- | :--- | :--- | :--- |
| $\bar{W}_q,\; W_q$ | Thời gian chờ trung bình trong hàng | phút | Giá trị thực nghiệm từ mô phỏng ($\bar{W}_q$) và giá trị giải tích Erlang-C ($W_q$). |
| $\bar{L}_q,\; L_q$ | Độ dài hàng đợi trung bình | khách | Số khách chờ trung bình theo thời gian (thực nghiệm $\bar{L}_q$ và lý thuyết $L_q$). |
| $\bar{W},\; W$ | Thời gian lưu hệ thống trung bình | phút | Tổng thời gian từ lúc khách vào đến lúc phục vụ xong (thực nghiệm $\bar{W}$ và lý thuyết $W$). |
| $\bar{L},\; L$ | Số khách trung bình trong hệ thống | khách | Tổng số khách đang chờ và đang được phục vụ (thực nghiệm $\bar{L}$ và lý thuyết $L$). |
| $\bar{\rho},\; \rho$ | Hệ số sử dụng quầy trung bình | không thứ nguyên | Tỷ lệ thời gian bận trung bình toàn bộ $c$ quầy, nằm trong khoảng $[0, 1)$. |
| $\bar{\rho}_k$ | Hệ số sử dụng thực tế từng quầy | không thứ nguyên | Tỷ lệ thời gian bận của riêng quầy $k \in \{1, \dots, c\}$ dùng để kiểm tra cảnh báo quá tải. |
| $c_{\min}$ | Số quầy tối thiểu khuyến nghị | quầy | Giá trị $c$ nhỏ nhất thỏa mãn điều kiện ổn định và $W_q \le X$. |

- **Các đầu ra bổ sung:**
  - **Bảng sai số tương đối ($\varepsilon$):** Độ lệch phần trăm giữa từng chỉ số thực nghiệm và giá trị giải tích Erlang-C tương ứng.
  - **Bảng thống kê SLA theo phân khúc:** Số khách đến, số khách đã phục vụ, số lượt và tỷ lệ (%) chờ vượt ngưỡng $\text{SLA}_{\max, i}$ của từng phân khúc khách hàng.
  - **Cảnh báo quá tải theo quầy:** Danh sách các quầy có hệ số sử dụng thực tế $\bar{\rho}_k$ vượt ngưỡng $\rho_{\text{warn}, j}$ đặc trưng của loại quầy đó.
  - **Bảng khảo sát độ nhạy theo lưu lượng ($\lambda$):** Bảng biến thiên các chỉ số giải tích $(W_q, L_q, \rho)$ tương ứng với từng mức $\lambda_k \in [\lambda_{\min}, \lambda_{\max}]$.
  - **Tệp xuất cục bộ (tùy chọn):** Báo cáo tổng hợp kết quả và nhật ký chuỗi sự kiện mô phỏng lưu theo đường dẫn tương đối.

# 4. Đặc tả Chức năng — Use Cases

## 4.1. Nhóm A — Lõi Mô phỏng & Phân tích Toán học (Phân hệ 1)

| Mã UC | Tên Use Case | Tác nhân được phép | Mô tả luồng chức năng cốt lõi |
| :--- | :--- | :--- | :--- |
| **UC-01** | **Vận hành mô phỏng sự kiện rời rạc (DES)** | Operations Analyst, Branch Manager | Mô phỏng một phiên làm việc từ $t = 0$ đến $T$ với bộ tham số hợp lệ (`BR-01`, `BR-02`); thu thập bộ chỉ số thực nghiệm ($\bar{W}_q, \bar{L}_q, \bar{W}, \bar{L}, \bar{\rho}, \bar{\rho}_k$) và tổng hợp kết quả vi phạm $\text{SLA}_{\max, i}$ cùng cảnh báo quá tải quầy. |
| **UC-02** | **Đối chiếu thực nghiệm với giải tích $M/M/c$** | Operations Analyst | Thực thi mô phỏng qua $R$ phiên độc lập để lấy trung bình thực nghiệm, tính bộ chỉ số lý thuyết chuẩn theo công thức Erlang-C ($W_q, L_q, W, L, \rho$) và lập bảng sai số tương đối ($\varepsilon$). |
| **UC-03** | **Khảo sát định biên quầy tối thiểu ($c_{\min}$)** | Operations Analyst, Branch Manager | Từ $(\lambda, \mu, X)$, duyệt miền ổn định theo công thức Erlang-C để xác định số quầy nhỏ nhất $c_{\min}$ thỏa mãn $W_q(c_{\min}) \le X$, kèm bảng so sánh nhanh các mức $c$ lân cận và một phiên mô phỏng DES với $c_{\min}$ quầy để đối chiếu. |
| **UC-04** | **Khảo sát độ nhạy lưu lượng khách đến ($\lambda$)** | Operations Analyst | Giữ cố định $(c, \mu)$, quét tốc độ khách đến $\lambda$ theo danh sách mức do chuyên viên nhập; với mỗi mức tính $\rho$, $W_q$ lý thuyết (Erlang-C) và $\bar{W}_q$ của một phiên mô phỏng DES; mức có $\rho \ge 1$ được đánh dấu "không ổn định" và không tính (`BR-01`). |

## 4.2. Nhóm B — Kịch bản, Giám sát & Điều phối (Phân hệ 2)

| Mã UC | Tên Use Case | Tác nhân được phép | Mô tả luồng chức năng cốt lõi |
| :--- | :--- | :--- | :--- |
| **UC-05** | **Nạp & Xác thực kịch bản cấu hình** | Operations Analyst, Branch Manager | Đọc tệp cấu hình kịch bản ngoài (JSON) theo đường dẫn tương đối; kiểm tra tính nhất quán của phân bổ phân khúc khách ($p_i, \text{SLA}_{\max, i}$) và cơ cấu quầy ($c_j, \rho_{\text{warn}, j}$); khởi tạo tập đối tượng kịch bản tương ứng. |
| **UC-06** | **Điều phối phiên thí nghiệm theo tác nhân** | Operations Analyst, Branch Manager | Xác định vai trò tác nhân đang thao tác, giới hạn đúng phạm vi chức năng thuộc thẩm quyền và kết nối các thành phần xử lý để thực thi trọn vẹn một phiên mô phỏng. |
| **UC-07** | **Ghi nhận nhật ký sự kiện & Cảnh báo vận hành** | Operations Analyst, Branch Manager | Lắng nghe các biến cố Đến/Rời phát sinh trong quá trình mô phỏng (chế độ chỉ đọc) để lưu vết lịch sử sự kiện; tiếp nhận kết quả chốt phiên để ghi nhận các cảnh báo vi phạm $\text{SLA}_{\max, i}$ và cảnh báo quá tải quầy ($\bar{\rho}_k > \rho_{\text{warn}, j}$). |
| **UC-08** | **Hiển thị kết quả & Xuất tệp báo cáo** | Operations Analyst, Branch Manager | Trình bày bảng chỉ số thực nghiệm, đối chiếu sai số Erlang-C, thống kê SLA theo phân khúc, cảnh báo quá tải quầy, khuyến nghị $c_{\min}$ và bảng độ nhạy $\lambda$ trên giao diện; hỗ trợ xuất kết quả và nhật ký ra tệp cục bộ (CSV) theo đường dẫn tương đối. |

# 5. Quy tắc Nghiệp vụ — Business Rules

Các quy tắc dưới đây là luật vận hành và đánh giá cốt lõi của bài toán, được cài đặt trực tiếp vào phương thức của các lớp nghiệp vụ ở cả hai phân hệ (thay vì chỉ kiểm tra kiểu/miền dữ liệu cơ bản ở tầng giao tiếp).

## 5.1. Nhóm 1 — Quy tắc Vận hành Hàng đợi & Định lượng Mô hình (Phân hệ 1)

- **BR-01 (Điều kiện ổn định trạng thái dừng):** Phiên mô phỏng chuẩn $M/M/c$ và phép tính giải tích Erlang-C chỉ hợp lệ khi cường độ lưu lượng thỏa mãn $\rho = \dfrac{\lambda}{c\mu} < 1$. Mọi cấu hình có $\rho \ge 1$ phải bị từ chối thực thi do hệ thống phân kỳ vô hạn, không tồn tại trạng thái cân bằng.
- **BR-02 (Bảo toàn FIFO & Tính đồng nhất tốc độ phục vụ):** Mọi khách hàng vào sảnh đều xếp chung một hàng đợi theo thứ tự đến trước phục vụ trước (FIFO), không ưu tiên chen hàng và không có khách bỏ về; thời gian phục vụ của mọi lượt giao dịch đều sinh từ cùng phân phối mũ tham số $\mu$, độc lập với phân khúc khách hàng và loại quầy.
- **BR-03 (Nguyên tắc điều phối không để quầy nhàn rỗi — Work-Conserving):** Mỗi quầy tại một thời điểm chỉ phục vụ tối đa 1 khách. Ngay khi một quầy hoàn tất giao dịch và hàng đợi đang có khách, hệ thống phải lập tức chuyển khách đứng đầu hàng vào quầy đó tại cùng mốc thời gian (không tồn tại trạng thái vừa có quầy rảnh vừa có khách chờ).
- **BR-04 (Quy tắc chốt biên dữ liệu & Tiêu chí định biên $c_{\min}$):**
  - *Biên thời gian mô phỏng ($t = T$):* Khi đồng hồ chạm mốc $T$, hệ thống ngừng xử lý biến cố mới và cộng nốt diện tích tích phân bậc thang trên đoạn $[t_{\text{last}}, T]$ cho $\bar{L}_q, \bar{L}, \bar{\rho}, \bar{\rho}_k$. Tại mốc cắt này, khách đang phục vụ dở (đã rời hàng đợi vào quầy) vẫn được tính vào $\bar{W}_q$ và thống kê SLA nhưng không tính vào $\bar{W}$ (chỉ tính trên khách đã hoàn tất rời quầy); khách còn đứng chờ trong hàng (chưa vào quầy) không đưa vào mẫu tính $\bar{W}_q, \bar{W}$ và SLA.
  - *Tiêu chí định biên ($c_{\min}$):* Số quầy khuyến nghị $c_{\min}$ được chọn là số nguyên nhỏ nhất trong miền ổn định ($c \ge \lfloor \lambda/\mu \rfloor + 1$) thỏa mãn thời gian chờ trung bình lý thuyết $W_q(c_{\min}) \le X$.

## 5.2. Nhóm 2 — Quy tắc Kịch bản, Đánh giá Hiệu năng & Phân quyền (Phân hệ 2)

- **BR-05 (Tính toàn vẹn cơ cấu kịch bản):** Một kịch bản vận hành hợp lệ phải bảo toàn phân phối xác suất của các phân khúc khách hàng ($\sum p_i = 1$) và khớp tổng số lượng từng loại quầy với tổng số quầy của phiên mô phỏng ($\sum c_j = c$).
- **BR-06 (Quy tắc xác định vi phạm SLA theo phân khúc):** Thời gian chờ xét cam kết chất lượng của mỗi khách chỉ tính từ lúc vào hàng đợi đến lúc bắt đầu được gọi vào quầy ($w_q = t_{\text{start}} - t_{\text{arrival}}$, không tính thời gian giao dịch); một lượt phục vụ bị tính là vi phạm SLA khi và chỉ khi $w_q > \text{SLA}_{\max, i}$ của phân khúc khách hàng tương ứng.
- **BR-07 (Quy tắc phát cảnh báo quá tải theo loại quầy):** Hệ thống đối chiếu hệ số sử dụng thực tế của từng quầy ($\bar{\rho}_k$) với ngưỡng cảnh báo $\rho_{\text{warn}, j}$ đặc trưng của loại quầy đó; khi vượt ngưỡng, hệ thống ghi nhận cảnh báo quá tải vận hành vào báo cáo mà không làm thay đổi năng lực phục vụ $\mu$.
- **BR-08 (Quy tắc phân quyền vận hành theo vai trò tác nhân):** Hệ thống áp dụng phân quyền theo vai trò: `Branch Manager` chỉ được phép chạy mô phỏng và định biên dựa trên các kịch bản cấu hình sẵn, không được phép chỉnh sửa trực tiếp tham số toán học thô hoặc kích hoạt chế độ kiểm định sai số giải tích và khảo sát độ nhạy của `Operations Analyst`.

# 6. Tổ chức Phát triển & Phân chia Trách nhiệm
Mục này xác định ranh giới sở hữu giữa hai thành viên nhằm đáp ứng định mức chia đều của dự án *(tách biệt với hai vai trò tác nhân sử dụng hệ thống ở Mục 3.1)*.

| Tiêu chí phân chia | Phân hệ 1 — Thành viên 1 (TV1) | Phân hệ 2 — Thành viên 2 (TV2) |
| :--- | :--- | :--- |
| **Phạm vi** | Khung thiết kế gốc & toàn bộ lõi mô phỏng DES, đối chiếu giải tích Erlang-C, khảo sát định biên $c_{\min}$ và độ nhạy lưu lượng $\lambda$. | Thực thể phân loại khách/quầy, nạp kịch bản cấu hình, giám sát nhật ký & cảnh báo sự kiện, điều phối phiên thí nghiệm và giao diện người dùng (hình thức UI do TV2 quyết định). |
| **Use Cases phụ trách (4 – 4)** | **UC-01, UC-02, UC-03, UC-04** | **UC-05, UC-06, UC-07, UC-08** |
| **Business Rules cài đặt (4 – 4)** | **BR-01, BR-02, BR-03, BR-04** | **BR-05, BR-06, BR-07, BR-08** |