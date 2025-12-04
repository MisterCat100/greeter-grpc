using Grpc.Core;

namespace GreeterServer.Services
{
    public class GreeterService(ILogger<GreeterService> _logger) : Greeter.GreeterBase
    {
        public override Task<HelloReply> SayHello(HelloRequest request,
            ServerCallContext context)
        {
            _logger.LogInformation("Получено сообщение от {Name}", request.Name);

            return Task.FromResult(new HelloReply
            {
                Message = $"Привет {request.Name}, время на сервере: {DateTime.Now:T}" 
            });
        }

        public override async Task SayHelloStream(HelloRequest request,
            IServerStreamWriter<HelloReply> responseStream,
            ServerCallContext context)
        {
            while (true)
            {
                await responseStream.WriteAsync(new HelloReply
                {
                    Message = $"Привет {request.Name}, время на сервере: {DateTime.Now:T}"
                });

                await Task.Delay(Random.Shared.Next(500, 2000));
            }
        }
    }
}
