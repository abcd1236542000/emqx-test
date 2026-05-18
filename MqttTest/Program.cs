using MQTTnet;
using MQTTnet.Client;

const string broker = "localhost";
const int port = 1883;
const string topic = "test/topic";

var mode = args.FirstOrDefault()?.ToLower();
if (mode is not ("pub" or "sub"))
{
    Console.WriteLine("用法: dotnet run -- pub | sub");
    return;
}

using var cts = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) => { e.Cancel = true; cts.Cancel(); };

var factory = new MqttFactory();
using var client = factory.CreateMqttClient();
var options = new MqttClientOptionsBuilder()
    .WithTcpServer(broker, port)
    .WithClientId($"csharp-{mode}-{Guid.NewGuid().ToString("N")[..6]}")
    .Build();

await client.ConnectAsync(options);
Console.WriteLine($"[{mode.ToUpper()}] 已連接至 {broker}:{port}");

if (mode == "sub")
{
    client.ApplicationMessageReceivedAsync += e =>
    {
        var payload = e.ApplicationMessage.ConvertPayloadToString();
        Console.WriteLine($"[收到] {e.ApplicationMessage.Topic} | {payload}");
        return Task.CompletedTask;
    };

    await client.SubscribeAsync(topic);
    Console.WriteLine($"[SUB] 訂閱 {topic}，等待訊息... (Ctrl+C 結束)");
    await Task.Delay(Timeout.Infinite, cts.Token).ContinueWith(_ => { });
}
else
{
    Console.WriteLine($"[PUB] 發布至 {topic}，每秒一則... (Ctrl+C 結束)\n");
    int count = 0;
    while (!cts.Token.IsCancellationRequested)
    {
        var message = new MqttApplicationMessageBuilder()
            .WithTopic(topic)
            .WithPayload($"Hello EMQX #{count++}")
            .Build();

        await client.PublishAsync(message, cts.Token);
        Console.WriteLine($"[發送] Hello EMQX #{count - 1}");
        await Task.Delay(1000, cts.Token).ContinueWith(_ => { });
    }
}

await client.DisconnectAsync();
Console.WriteLine("已斷線。");
