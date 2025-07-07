# SignalRServer

一個使用 ASP.NET SignalR 2.4.3 的即時通訊伺服器專案，目標是提供 WebSocket 功能，實現即時訊息推送、廣播等功能。此專案使用 .NET 9 作為目標框架。

## 專案特色

- 使用 [ASP.NET SignalR 2.4.3](https://www.nuget.org/packages/Microsoft.AspNet.SignalR)
- 使用 `Newtonsoft.Json` 處理 JSON 序列化

本專案使用的是 ASP.NET SignalR（非 ASP.NET Core SignalR），請依需求選擇相對應架構。

---

## 開發環境需求

- [.NET 9 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- Visual Studio 2022 或更新版本（或其他支援 .NET 9 的編輯器）
- Git（若從 GitHub 下載原始碼）

---

## 安裝與啟動方式

### 1. 下載原始碼

```bash
git clone https://github.com/your-username/SignalRServer.git
cd SignalRServer

### 2. 還原套件

dotnet restore

### 3. 編譯專案

dotnet build

### 4. 啟動伺服器

dotnet run
