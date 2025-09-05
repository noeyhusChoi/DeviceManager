using Device.Abstractions;

namespace Device.Devices
{
    public sealed class IdScannerDevice : IDevice
    {
        private readonly ITransport _transport;
        private readonly SemaphoreSlim _ioGate = new(1, 1);

        private int _failThreshold; // 통신 실패 카운트(스냅샷용)

        public string Name { get; }
        public string Model { get; }

        public IdScannerDevice(DeviceDescriptor desc, ITransport transport)
        {
            Name = desc.Name;
            Model = desc.Model;
            _transport = transport;
        }

        public async Task InitializeAsync(CancellationToken ct = default)
        {
            try
            {
                if (_transport.IsOpen)
                    await _transport.CloseAsync(ct);

                if (!_transport.IsOpen)
                    await _transport.OpenAsync(ct);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to open transport", ex);
            }
        }

        public async Task<DeviceStatusSnapshot> GetStatusAsync(CancellationToken ct = default, string temp = "")
        {
            await _ioGate.WaitAsync(ct);
            try
            {
                return new DeviceStatusSnapshot
                (
                    Name: Name,
                    Model: Model,
                    Kind: "NULL",
                    IsPortError: !_transport.IsOpen,
                    IsCommError: false,
                    Timestamp: DateTimeOffset.UtcNow,
                    Alarms: null
                );
            }
            finally { _ioGate.Release(); }
        }

        public async Task<CommandResult> ExecuteAsync(DeviceCommand command, CancellationToken ct = default)
        {
            //await InitializeAsync(ct);

            await _ioGate.WaitAsync(ct);
            try
            {
                // TODO : 명령어 처리 로직 구현
                switch (command.Name)
                {
                    case "ID.TODO":
                        return new(false, $"Unknown command {command.Name}");

                    default:
                        return new(false, $"Unknown command {command.Name}");
                }
            }
            finally { _ioGate.Release(); }
        }
    }
}
