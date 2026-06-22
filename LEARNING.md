# Lộ trình học GHTK API (gõ lại từng commit)

Repo này chứa branch `learning` — mỗi commit là **một bài**. Học bằng cách checkout commit trước, xem diff, **gõ lại** (không copy/paste), rồi `dotnet build`.

## Cách học

```bash
git clone -b learning https://github.com/haiducvu/ghtkapi.git ghtkapi-practice
cd ghtkapi-practice

# Xem danh sách bài
git log --oneline --reverse

# Ví dụ: đang ở bài 03, muốn xem bài 04 cần thêm gì
git diff HEAD..HEAD~0  # đang ở bài hiện tại
git show --stat HEAD   # file thay đổi ở bài này

# So với bài trước
git diff HEAD~1..HEAD
```

**Quy trình mỗi buổi:** đọc message commit → `git diff HEAD~1..HEAD` → đóng IDE → gõ lại → `dotnet build` → so diff còn lại.

## Danh sách bài

| # | Commit | Nội dung |
|---|--------|----------|
| 01 | lesson-01 | Khởi tạo repo, README |
| 02 | lesson-02 | Domain: Entity + IOrderRepository |
| 03 | lesson-03 | MongoDB repository |
| 04 | lesson-04 | Web API skeleton (Program.cs, Models) |
| 05 | lesson-05 | ShipmentServiceController (map tay) |
| 06 | lesson-06 | Custom auth handler (X-Client-Source) |
| 07 | lesson-07 | Wire auth vào Program.cs |
| 08 | lesson-08 | SqlServer client authentication |
| 09 | lesson-09 | Factory + Remote auth handler |
| 10 | lesson-10 | ClientAuthentication.Api |
| 11 | lesson-11 | Integration tests |
| 12 | lesson-12 | AutoMapper |
| 13 | lesson-13 | MongoDB auth handler |
| 14 | lesson-14 | Docker Compose |

Branch `master` = code hoàn chỉnh (tham khảo).
