namespace SmartDelivery;

public class DeliveryCenter
{
    private  Shipment?[] shipments = new Shipment?[20];

    public string CenterName { get; set; }

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    public Shipment? this[int index]
    {
        get => index >= 0 && index < shipments.Length ? shipments[index] : null;
        set
        {
            if (index >= 0 && index < shipments.Length)
                shipments[index] = value;
        }
    }

    public Shipment? this[string trackingCode]
    {
        get
        {
            foreach (Shipment? shipment in shipments)
            {
                if (shipment is not null && shipment.TrackingCode == trackingCode)
                    return shipment;
            }

            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] is null)
            {
                shipments[i] = shipment;
                return true;
            }
        }

        return false;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < shipments.Length; i++)
        {
            if (shipments[i] is not null && shipments[i]!.TrackingCode == trackingCode)
            {
                shipments[i] = null;
                return true;
            }
        }

        return false;
    }

    public void PrintAllShipments()
    {
        foreach (Shipment? shipment in shipments)
        {
            shipment?.PrintShipment();
        }
    }
}
