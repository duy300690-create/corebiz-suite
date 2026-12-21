---
trigger: always_on
description: Quy tắc dự án .NET và quy trình làm việc với AI Agent
---

# QUY TẮC DỰ ÁN .NET & QUY TRÌNH LÀM VIỆC VỚI AI AGENT

## 1. Nguyên tắc giao tiếp & phạm vi chỉnh sửa
- Trả lời ngắn gọn, đi thẳng vào giải pháp kỹ thuật; giải thích bằng tiếng Việt, giữ nguyên thuật ngữ chuyên ngành tiếng Anh (Dependency Injection, Middleware, DTO, Entity, Transaction...).
- Chỉ sửa đúng các file và đoạn code liên quan đến yêu cầu hiện tại. Không tự ý refactor, đổi tên biến, hoặc format lại toàn bộ file không liên quan.
- Trước khi thực hiện thay đổi lớn ảnh hưởng nhiều tầng (Database, API Contract, Core Service), liệt kê ngắn gọn danh sách file dự kiến sửa và chờ xác nhận.
- Không tự ý nâng cấp phiên bản package NuGet hoặc thêm thư viện bên thứ ba nếu chưa được yêu cầu.

## 2. Kiến trúc & Phân tách trách nhiệm
- Tuân thủ chặt chẽ phân tách tầng:
  - **Presentation / API / UI (Controllers, Razor Pages, Blazor Components):** Chỉ nhận request, validate đầu vào cơ bản, gọi Service và trả response. Tuyệt đối không viết logic nghiệp vụ hoặc truy vấn DB trực tiếp tại đây.
  - **Application / Business Logic (Services):** Chứa nghiệp vụ chính, xử lý transaction, mapping DTO và gọi Repository/Data Access.
  - **Data Access (Repositories / DbContext / Dapper):** Chỉ thực hiện truy vấn và lưu trữ dữ liệu; không chứa luật nghiệp vụ.
- Không trả trực tiếp Entity (bảng DB) ra ngoài API response; luôn dùng **DTO** (Request/Response models) để tránh lộ cấu trúc bảng và lỗi vòng lặp tham chiếu.

## 3. Chuẩn viết code C# & .NET
- Sử dụng cú pháp C# hiện đại (File-scoped namespaces, Primary Constructors khi phù hợp, Pattern Matching, `Nullable` enabled).
- **Bất đồng bộ (Async/Await):**
  - Mọi tác vụ I/O (DB, HTTP, File) đều phải dùng `async/await` và truyền `CancellationToken` xuyên suốt từ Controller xuống Service/Repository.
  - Không dùng `.Result` hoặc `.Wait()` gây nguy cơ deadlock.
- **Quy ước đặt tên:**
  - Class, Method, Property, Enum: `PascalCase`.
  - Biến cục bộ, tham số: `camelCase`.
  - Private readonly field: `_camelCase`.
  - Interface: bắt đầu bằng `I` (ví dụ: `IPatientService`).
  - Method bất đồng bộ: kết thúc bằng hậu tố `Async` (ví dụ: `GetByIdAsync`).
- **Xử lý chuỗi & mã hóa:** Đảm bảo hỗ trợ đầy đủ Unicode / UTF-8 cho dữ liệu tiếng Việt; không hardcode chuỗi cấu hình, connection string hay secret trong source code.

## 4. Cơ sở dữ liệu & Hiệu năng (EF Core / Dapper / SQL)
- Luôn dùng **Parameterized Queries** để chống SQL Injection; tuyệt đối không nối chuỗi SQL trực tiếp từ dữ liệu người dùng nhập.
- Với các truy vấn chỉ đọc danh sách/chi tiết không cần cập nhật, sử dụng `.AsNoTracking()` (nếu dùng EF Core) để tối ưu bộ nhớ.
- Tránh lỗi **N+1 Query**: chủ động dùng `Include`, projection (`Select` thẳng sang DTO), hoặc gom truy vấn theo lô (`Where(x => ids.Contains(x.Id))`).
- Các thao tác ghi dữ liệu liên quan nhiều bảng bắt buộc bọc trong **Transaction** và rollback đầy đủ khi phát sinh ngoại lệ.
- Phân trang bắt buộc ở tầng truy vấn dữ liệu (`Skip`/`Take` hoặc `OFFSET`/`FETCH`) cho các danh sách lớn; không tải toàn bộ bảng về bộ nhớ rồi mới cắt.
- **Ràng buộc cha - con & Xóa mềm (Restrict Delete & Soft Delete):** Không tự ý xóa đồng bộ (Cascade Delete) bản ghi cha cùng các bản ghi con. Trước khi xóa bản ghi cha, bắt buộc kiểm tra các bảng con liên kết và trạng thái chứng từ; nếu còn dữ liệu liên quan hoặc trạng thái không cho phép xóa, phải chặn lại và trả về thông báo lỗi chi tiết (nêu rõ đang vướng chứng từ/trạng thái nào). Ưu tiên xóa mềm (cập nhật trạng thái / cờ hoạt động) thay vì xóa vật lý (`DELETE`).

## 5. Xử lý lỗi, Logging & Bảo mật
- Không nuốt lỗi (`catch (Exception) {}` rỗng). Bắt đúng loại ngoại lệ cụ thể hoặc ghi log kèm ngữ cảnh (`ILogger<T>`) trước khi ném lại hoặc trả mã lỗi chuẩn (`ProblemDetails`).
- Không ghi log các thông tin nhạy cảm (mật khẩu, token, thông tin cá nhân/y tế nhạy cảm của người dùng).
- Kiểm tra phân quyền và quyền sở hữu dữ liệu ở tầng xử lý nghiệp vụ, không chỉ ẩn nút trên giao diện.

## 6. Kiểm tra sau khi sửa code (Verification Workflow)
- Sau khi tạo hoặc sửa code, kiểm tra lại:
  1. Đã đăng ký đầy đủ các service mới vào Dependency Injection container (`Program.cs` / Extension methods) chưa.
  2. Các import (`using`) và kiểu dữ liệu nullable có cảnh báo biên dịch nào không.
  3. Nếu có thay đổi schema/DTO, các chỗ gọi liên quan trong solution đã được cập nhật đồng bộ chưa.
