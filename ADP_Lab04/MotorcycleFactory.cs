using ADP_Lab04.Transports;

namespace ADP_Lab04.Creator;

public class MotorcycleFactory: TransportFactory
{
    public override ITransport CreateTransport(double speed, string model)
    {
        return new Motorcycle(model, speed);
    }
}