namespace SmartDelivery;

public class Shipment
{
    private readonly string trackingCode;
    private string description = "Unknown";
    private double weight = 1;
    private decimal deliveryFee = 50;

    public string TrackingCode => trackingCode;

    public string Description
    {
        get => description;
        set
        {
            if (!string.IsNullOrWhiteSpace(value))
                description = value;
        }
    }

    public double Weight
    {
        get => weight;
        set
        {
            if (value > 0)
                weight = value;
        }
    }


    public decimal DeliveryFee
    {
        get => deliveryFee;
        private set
        {
            if (value > 0)
                deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => DeliveryFee + (decimal)(Weight * 5);

    public Shipment(string trackingCode)
        : this(trackingCode, "Unknown", 1, 50, new DeliveryAddress("Unknown", "Unknown", 0))
    {
    }

    public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
    {
        this.trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        if (newFee > 0)
            DeliveryFee = newFee;
    }

    protected virtual void PrintAdditionalDetails()
    {
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code: {TrackingCode}");
        Console.WriteLine($"Description: {Description}");
        Console.WriteLine($"Weight (KG): {Weight}");
        Console.WriteLine($"Delivery Fee (EGP): {DeliveryFee}");
        Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
        PrintAdditionalDetails();
        Console.WriteLine($"Estimated Cost (EGP): {EstimatedCost}");
        Console.WriteLine("------------------------------");
    }
}
