using ProjetoAcademiaAPI.Domain.Entities;
using System.Threading.Channels;

namespace ProjetoAcademiaAPI.Api.Logging
{
    internal sealed class ApiLogQueue
    {
        private const int Capacity = 1_000;

        private readonly Channel<ApiLog> _channel = Channel.CreateBounded<ApiLog>(new BoundedChannelOptions(Capacity)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true
        });

        public ChannelReader<ApiLog> Reader => _channel.Reader;

        public void Enqueue(ApiLog log)
        {
            _channel.Writer.TryWrite(log);
        }
    }
}
