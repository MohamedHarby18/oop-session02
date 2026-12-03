namespace SmartDelivery;

public class InternationalShipment : Shipment
{
    private string destinationCountry = "Unknown";
    private decimal customsFee;

    public string DestinationCountry
    {
        get => destinationCountry;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => customsFee;
        set
        {
            if (value >= 0)
                customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5) + CustomsFee;

    public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        base.PrintShipment();
    }

    protected override void PrintAdditionalDetails()
    {
        Console.WriteLine($"Destination Country: {DestinationCountry}");
        Console.WriteLine($"Customs Fee (EGP): {CustomsFee}");
    }
}
