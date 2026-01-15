using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using SignalRServerApp.Hubs;
using FirebaseAdmin;
using FirebaseAdmin.Messaging;
using Google.Apis.Auth.OAuth2;
using Microsoft.AspNetCore.Http;
using System;

var builder = WebApplication.CreateBuilder(args);

// 初始化 Firebase (確保 service-account.json 在運行目錄下)
if (FirebaseApp.DefaultInstance == null)
{
    FirebaseApp.Create(new AppOptions()
    {
        Credential = GoogleCredential.FromFile("service-account.json")
    });
}

// ���U�A��
builder.Services.AddSignalR();
builder.Services.AddControllers(); // 加入 Controller 支援，用於接收 Postman 請求

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

// �ϥ� CORS
app.UseCors("AllowAll");

// �]�w Hub ����
app.MapHub<DashboardMCHub>("/dashboardmc");

// --- 新增：測試用的 API 端點 ---
// 不用寫 Controller 類別也能直接測試發送 FCM
app.MapPost("/api/push/send", async (NotificationRequest request) =>
{
    var message = new Message()
    {
        Token = request.DeviceToken,
        Notification = new Notification()
        {
            Title = request.Title,
            Body = request.Body
        },
        Data = new Dictionary<string, string>()
        {
            { "click_action", "FLUTTER_NOTIFICATION_CLICK" }
        }
    };

    try
    {
        string response = await FirebaseMessaging.DefaultInstance.SendAsync(message);
        return Results.Ok(new { Success = true, MessageId = response });
    }
    catch (Exception ex)
    {
        return Results.BadRequest(new { Success = false, Error = ex.Message });
    }
});

// �Ұʦ��A��
app.Run("http://0.0.0.0:5000");

// 定義接收的資料結構
public record NotificationRequest(string DeviceToken, string Title, string Body);