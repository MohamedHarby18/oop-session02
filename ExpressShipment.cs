namespace SmartDelivery;

public class ExpressShipment : Shipment
{
    private decimal extraFee;

    public decimal ExtraFee
    {
        get => extraFee;
        set
        {
            if (value >= 0)
                extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + ExtraFee;

    public ExpressShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        base.PrintShipment();
    }

    protected override void PrintAdditionalDetails()
    {
        Console.WriteLine($"Extra Fee (EGP): {ExtraFee}");
    }
}
