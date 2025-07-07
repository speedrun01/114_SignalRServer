using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Text.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using SignalRServerApp.Hubs;

var builder = WebApplication.CreateBuilder(args);

// 註冊服務
builder.Services.AddSignalR();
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

// 使用 CORS
app.UseCors("AllowAll");

// 設定 Hub 路由
app.MapHub<DashboardMCHub>("/dashboardmc");

// 啟動伺服器
app.Run("http://0.0.0.0:5000");