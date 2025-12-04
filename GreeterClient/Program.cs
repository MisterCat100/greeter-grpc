using GreeterServer;
using Grpc.Core;
using Grpc.Net.Client;

var channel = GrpcChannel.ForAddress("https://localhost:7205");
var client = new Greeter.GreeterClient(channel);

string? name;
while (true)
{
    Console.Write("Введите ваше имя -> ");
    name = Console.ReadLine();

    if (!string.IsNullOrEmpty(name))
        break;
}
var reply = await client.SayHelloAsync(new HelloRequest { Name = name });
Console.WriteLine("Ответ сервера: " + reply.Message);

using var streamingCall = client.SayHelloStream(new HelloRequest { Name = name });

await foreach (var response in streamingCall.ResponseStream.ReadAllAsync())
{
    Console.WriteLine("Ответ стрима: " + reply.Message);
}