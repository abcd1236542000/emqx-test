# EMQX MQTT TEST

EMQX 雙節點叢集 + C# MQTT 測試客戶端。

## 環境需求

- Docker & Docker Compose
- .NET 8 SDK
- VS Code + C# Dev Kit（選用，用於 debug）

## 快速開始

### 1. 啟動 EMQX 叢集

```bash
docker-compose up -d
```

| 服務 | 位址 |
|------|------|
| Dashboard | http://localhost:18083 |
| MQTT TCP | localhost:1883 |
| MQTT WebSocket | localhost:8083 |
| MQTT TLS | localhost:8883 |
| MQTT WSS | localhost:8084 |

> 首次登入 Dashboard 帳號為 `admin`，密碼於第一次登入時設定。

### 2. 執行測試客戶端

開兩個終端機：

```bash
# 終端機 1：先啟動訂閱端
cd MqttTest
dotnet run -- sub

# 終端機 2：再啟動發布端
cd MqttTest
dotnet run -- pub
```

預期輸出：

```
# SUB 視窗
[SUB] 已連接至 localhost:1883
[SUB] 訂閱 test/topic，等待訊息... (Ctrl+C 結束)
[收到] test/topic | Hello EMQX #0
[收到] test/topic | Hello EMQX #1

# PUB 視窗
[PUB] 已連接至 localhost:1883
[PUB] 發布至 test/topic，每秒一則... (Ctrl+C 結束)
[發送] Hello EMQX #0
[發送] Hello EMQX #1
```

### 3. VS Code Debug

開啟「執行與偵錯」面板（`Ctrl+Shift+D`）：

- **MQTT Subscriber** — 啟動訂閱端
- **MQTT Publisher** — 啟動發布端

兩個設定可同時執行，各自開獨立 Terminal，可下中斷點偵錯。

## 架構說明

```
┌─────────────┐     TCP 1883     ┌─────────────────────┐
│  C# PUB     │ ───────────────▶ │                     │
└─────────────┘                  │   EMQX Cluster      │
                                 │  (node1 + node2)    │
┌─────────────┐     TCP 1883     │                     │
│  C# SUB     │ ◀─────────────── │                     │
└─────────────┘   Broker Push    └─────────────────────┘
```

- 傳輸層：TCP 長連線，Broker 主動 Push，非輪詢
- 套件：[MQTTnet 4.x](https://github.com/dotnet/MQTTnet)
- EMQX：開源版 5.8.3，雙節點 Static 叢集

## 停止服務

```bash
docker-compose down
```

---

## EMQX Cloud（雲端託管版）

本 TEST 使用自架版，若要改接 EMQX Cloud 只需替換連線端點與認證資訊。

### 部署方案比較

| 方案 | 適用情境 | 備註 |
|------|---------|------|
| **Serverless** | 開發測試、低流量 | 按用量計費，自動擴縮 |
| **Dedicated Flex** | 生產環境 | 獨立資源，可設定 VPC Peering |
| **BYOC** | 資料不離境需求 | 部署在自己的雲端帳號內 |

### 連線端點格式

| 協定 | Serverless | Dedicated |
|------|-----------|-----------|
| MQTT TCP | 不支援（僅 TLS） | `{host}:1883` |
| MQTT TLS | `{host}:8883` | `{host}:8883` |
| WebSocket | 不支援（僅 WSS） | `{host}:8083` |
| WebSocket TLS | `{host}:8084` | `{host}:8084` |

> Serverless 強制要求 TLS，不開放明文連線。

### 替換本地設定為 Cloud

修改 `MqttTest/Program.cs` 頂部常數：

```csharp
const string broker = "your-deployment.emqxsl.com";  // Cloud 端點
const int port = 8883;                                 // TLS port
```

並在 `MqttClientOptionsBuilder` 加上 TLS 與認證：

```csharp
var options = new MqttClientOptionsBuilder()
    .WithTcpServer(broker, port)
    .WithTls()
    .WithCredentials("your-username", "your-password")
    .WithClientId($"csharp-{mode}-{Guid.NewGuid().ToString("N")[..6]}")
    .Build();
```

### 支援的客戶端 SDK

| 語言 | 推薦套件 |
|------|---------|
| C# | MQTTnet |
| Python | Paho-MQTT |
| Go | paho.mqtt.golang |
| Java | Eclipse Paho |
| JavaScript | MQTT.js |
| Embedded | Arduino / ESP8266 |

完整文件：https://docs.emqx.com/en/cloud/latest/
