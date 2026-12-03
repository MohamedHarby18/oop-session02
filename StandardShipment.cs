namespace SmartDelivery;

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode)
        : base(trackingCode)
    {
    }

    public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
    }
}
