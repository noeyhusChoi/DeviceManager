// Core/TransportFactory.cs
using Device.Abstractions;

namespace Device.Transport;

public static class TransportFactory
{
    public static ITransport Create(DeviceDescriptor d)
    {
        switch (d.TransportType?.ToUpperInvariant())
        {
            case "SERIAL":
                {
                    var (port, baud) = ParseSerial(d.TransportParam);
                    return new SerialTransport(port, baud);
                }
            case "TCP":
                {
                    var (host, port) = ParseHostPort(d.TransportParam);
                    return new TcpTransport(host, port);
                }
            case "MODBUS_RTU":
                {
                    var (port, baud) = ParseSerial(d.TransportParam);
                    return new ModbusRtuTransport(port, baud);
                }
            case "PR22":
                {
                    return new Pr22Transport();
                }
            default:
                throw new NotSupportedException($"Unknown transport: {d.TransportType}");
        }
    }

    private static (string port, int baud) ParseSerial(string s)
    {
        var sp = s.Split('@', StringSplitOptions.RemoveEmptyEntries);
        return (sp[0], sp.Length > 1 && int.TryParse(sp[1], out var b) ? b : 9600);
    }

    private static (string host, int port) ParseHostPort(string s)
    {
        var hp = s.Split(':', StringSplitOptions.RemoveEmptyEntries);
        return (hp[0], hp.Length > 1 && int.TryParse(hp[1], out var p) ? p : 502);
    }
}
