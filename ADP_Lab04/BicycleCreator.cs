using ADP_Lab04.Transports;

namespace ADP_Lab04;

public class BicycleCreator: TransportFactory
{
    public override ITransport CreateTransport(double speed, string model)
    {
        return new Bicycle(model, speed);
    }
}