# ghlearning-network-telnet-sample

[![.NET](https://github.com/gordon-hung/ghlearning-network-telnet-sample/actions/workflows/dotnet.yml/badge.svg)](https://github.com/gordon-hung/ghlearning-network-telnet-sample/actions/workflows/dotnet.yml) [![Ask DeepWiki](https://deepwiki.com/badge.svg)](https://deepwiki.com/gordon-hung/ghlearning-network-telnet-sample) [![codecov](https://codecov.io/gh/gordon-hung/ghlearning-network-telnet-sample/graph/badge.svg)](https://codecov.io/gh/gordon-hung/ghlearning-network-telnet-sample)

[English](README.md) | **繁體中文**

模擬以 `telnet <host> <port>` 檢查連接埠的 ASP.NET Core Web API：先用 DNS 解析網域，再嘗試對指定連接埠建立 TCP 連線，並回報是否連線成功。

`telnet` 用來與執行 telnet 伺服器服務的電腦溝通，也常被用來確認遠端主機的某個 TCP 連接埠是否可連線。

```sh
telnet [/a] [/e <escapechar>] [/f <filename>] [/l <username>] [/t {vt100 | vt52 | ansi | vtnt}] [<host> [<port>]] [/?]
telnet google.com 443
```

## 技術堆疊

- .NET 11 / ASP.NET Core Web API
- `System.Net.Sockets.TcpClient` 與 DnsClient（`ILookupClient`）
- Swagger UI（Swashbuckle）
- xUnit 與 NSubstitute

## 專案結構

| 專案 | 職責 |
|---|---|
| `TelnetSample` | Web API。`TelnetController` 解析網域後連線到指定連接埠，最多等待 15 秒。`Services/ITcpConnection` 包裝 `TcpClient`（實作為 `TcpConnection`），讓 controller 可以測試。 |
| `TelnetSample.UnitTest` | Controller 與 `TcpConnection`（連線到本機的 `TcpListener`）的單元測試。 |

## API

| 方法 | 路由 | 說明 |
|---|---|---|
| GET | `/api/telnet/{domain}?queryType=A&port=443` | 回傳連線成功（`連線成功`）、逾時（`逾時連線`）或失敗（`連線失敗`）的訊息。`{domain}` 可為主機名稱或 IP 位址。 |
| GET | `/api/info` | 機器名稱、主機名稱、主機 IP、執行環境、作業系統版本與處理器數量。 |
| GET | `/healthz` | 健康檢查。 |

## 快速開始

先安裝 [.NET 11 SDK](https://dotnet.microsoft.com/download)。

```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project TelnetSample
```

開啟 `/swagger` 試用 API，或使用 `TelnetSample/TelnetSample.http`。

## 給 AI 代理

儲存庫慣例與指令請見 [AGENTS.md](AGENTS.md)。
