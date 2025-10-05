using ADP_Lab04.Transports;

namespace ADP_Lab04.Creator;

public class PlaneFactory: TransportFactory
{
    public override ITransport CreateTransport(double speed, string model)
    {
        return new Plane(model, speed);
    }
}