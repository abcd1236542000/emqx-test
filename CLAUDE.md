# EMQX TEST - CLAUDE.md

## 專案概覽
本專案是 EMQX MQTT Broker 的 TEST，包含 Docker 叢集設定與 C# 測試客戶端。

## 專案結構
```
EMQX/
  docker-compose.yml     # EMQX 雙節點叢集（emqx/emqx:5.8.3）
  MqttTest/
    Program.cs           # MQTT 測試客戶端（pub/sub 模式）
    MqttTest.csproj      # .NET 8，使用 MQTTnet 4.x
  .vscode/
    launch.json          # 兩個 debug 設定：Publisher / Subscriber
    tasks.json           # build task
```

## 啟動方式

### 1. 啟動 EMQX
```bash
docker-compose up -d
```
- Dashboard: http://localhost:18083（帳密：admin / public）
- MQTT TCP: localhost:1883
- MQTT WS:  localhost:8083

### 2. 執行測試客戶端
```bash
cd MqttTest
dotnet run -- sub   # 訂閱端（先啟動）
dotnet run -- pub   # 發布端（另開終端機）
```

或在 VS Code 用 F5 選擇 **MQTT Subscriber** / **MQTT Publisher**。

## 關鍵設定
- Topic: `test/topic`
- Broker: `localhost:1883`（TCP，無 TLS，無帳密）
- EMQX 映像: `emqx/emqx:5.8.3`（開源版，集群免授權）

## 注意事項
- EMQX 6.x 企業版 Community License 不支援多節點叢集，須用 5.x 開源版
- MQTTnet 使用 TCP 長連線 + 背景 ReadLoop，不是輪詢
- Retained Message 只保留最後一則，與傳統 Queue 不同

## 切換至 EMQX Cloud

若要改接 EMQX Cloud（託管版），修改 `Program.cs` 頂部：

```csharp
const string broker = "your-deployment.emqxsl.com";
const int port = 8883;
```

並在 options builder 加上：
```csharp
.WithTls()
.WithCredentials("username", "password")
```

### Cloud 部署方案
- **Serverless**：按量計費，強制 TLS，適合 TEST / 測試
- **Dedicated Flex**：獨立資源，支援 VPC Peering，適合生產
- **BYOC**：部署在自己雲端帳號，資料不離境

文件：https://docs.emqx.com/en/cloud/latest/
