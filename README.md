# Issue Tracker - 專案說明

## 前置需求
- .NET Core 8 SDK
- SQL Server (本機或遠端)

## 快速開始

### 1. 建立專案
```bash
dotnet new webapi -n IssueTracker
cd IssueTracker
```

### 2. 把 src/ 下的檔案複製進去
或直接把整個 IssueTracker 資料夾覆蓋。

### 3. 還原套件
```bash
dotnet restore
```

### 4. 修改連線字串
編輯 `appsettings.json`，改成你的 SQL Server 連線：
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=IssueTracker;User Id=YOUR_USER;Password=YOUR_PASS"
}
```

### 5. 執行
```bash
dotnet run
```

API 會在 `https://localhost:5001` 或 `http://localhost:5000` 運行。

### 6. 打開前端
用瀏覽器打開 `Frontend/index.html`

> 💡 VS Code 可用 Live Server 套件開啟 HTML

---

## API Endpoints

| Method | Endpoint | 說明 |
|--------|----------|------|
| GET | `/api/issues` | 取得所有 issues |
| GET | `/api/issues/{id}` | 取得單筆 |
| POST | `/api/issues` | 新增 |
| PUT | `/api/issues/{id}` | 修改 |
| DELETE | `/api/issues/{id}` | 刪除 |
| GET | `/api/issues/{id}/comments` | 取得留言 |
| POST | `/api/issues/{id}/comments` | 新增留言 |
| DELETE | `/api/issues/comments/{id}` | 刪除留言 |

---

## 技術栈
- 後端：.NET Core 8 + Entity Framework Core + SQL Server
- 前端：Bootstrap 5 + jQuery