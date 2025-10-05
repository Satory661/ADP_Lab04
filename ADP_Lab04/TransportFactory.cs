using ADP_Lab04.Transports;

namespace ADP_Lab04.Creator;

public abstract class TransportFactory
{
    public abstract ITransport CreateTransport(double speed = 100, string model = "Default");
}