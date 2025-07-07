using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.SignalR;
using SignalRServerApp.Models;
using System.Collections.Generic;
using Newtonsoft.Json;

namespace SignalRServerApp.Hubs
{
    public class DashboardMCHub : Hub
    {
        public async Task ProcessStatus(string jsonData)
        {
            // 確保 jsonData 非空
            if (string.IsNullOrWhiteSpace(jsonData))
            {
                await Clients.All.SendAsync("ReceiveMachineStatus", new { error = "Invalid JSON data" });
                return;
            }

            try
            {
                // 解析 JSON
                var data = JsonConvert.DeserializeObject<Dictionary<string, object>>(jsonData);

                if (data == null)
                {
                    await Clients.All.SendAsync("ReceiveMachineStatus", new { error = "Deserialization returned null" });
                    return;
                }

                var processedData = new Dictionary<string, string>();

                foreach (var key in data.Keys)
                {
                    string value = ExtractStatus(data[key]);
                    processedData[key] = value;
                }

                // 發送處理後的結果
                await Clients.All.SendAsync("ReceiveMachineStatus", processedData);
            }
            catch (JsonException ex)
            {
                await Clients.All.SendAsync("ReceiveMachineStatus", new { error = "JSON parsing error", details = ex.Message });
            }
            catch (Exception ex)
            {
                await Clients.All.SendAsync("ReceiveMachineStatus", new { error = "Unexpected error", details = ex.Message });
            }
        }

        private string ExtractStatus(object value)
        {
            if (value == null)
            {
                return "Yellow"; // 黃燈
            }

            if (value is string stringValue)
            {
                if (string.IsNullOrEmpty(stringValue))
                {
                    return "Yellow"; // 黃燈
                }
                else if (stringValue == "R" || stringValue.IndexOf("Error", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    return "Red"; // 紅燈
                }
                else
                {
                    return "Green"; // 綠燈
                }
            }
            else if (value is Newtonsoft.Json.Linq.JObject objValue)
            {
                // 如果是巢狀 JSON，則解析內部的 `status` 欄位
                var statusField = objValue["status"]?.ToString();
                return ExtractStatus(statusField);
            }

            return "Yellow"; // 預設為黃燈
        }
    }
}
