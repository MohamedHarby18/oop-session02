using SmartDelivery;

static string ReadText(string label)
{
    Console.Write($"{label}: ");
    return Console.ReadLine() ?? string.Empty;
}

static double ReadDouble(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        if (double.TryParse(Console.ReadLine(), out double value))
            return value;

        Console.WriteLine("Invalid number, try again.");
    }
}

static decimal ReadDecimal(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        if (decimal.TryParse(Console.ReadLine(), out decimal value))
            return value;

        Console.WriteLine("Invalid number, try again.");
    }
}

static int ReadInteger(string label)
{
    while (true)
    {
        Console.Write($"{label}: ");
        if (int.TryParse(Console.ReadLine(), out int value))
            return value;

        Console.WriteLine("Invalid number, try again.");
    }
}

static DeliveryAddress ReadAddress()
{
    string city = ReadText("City");
    string street = ReadText("Street");
    int buildingNumber = ReadInteger("Building Number");
    return new DeliveryAddress(city, street, buildingNumber);
}

static void AddAndReport(DeliveryCenter center, Shipment shipment)
{
    if (center.AddShipment(shipment))
        Console.WriteLine("Shipment Added Successfully.");
}

var center = new DeliveryCenter("Unknown");
center.CenterName = ReadText("Enter Delivery Center Name");

Console.WriteLine("\n--- Standard Shipment ---");
var standard = new StandardShipment(
    ReadText("Tracking Code"),
    ReadText("Description"),
    ReadDouble("Weight"),
    ReadDecimal("Delivery Fee"),
    ReadAddress());

Console.WriteLine("\n--- Express Shipment ---");
var express = new ExpressShipment(
    ReadText("Tracking Code"),
    ReadText("Description"),
    ReadDouble("Weight"),
    ReadDecimal("Delivery Fee"),
    ReadAddress(),
    ReadDecimal("Extra Fee"));

Console.WriteLine("\n--- International Shipment ---");
var international = new InternationalShipment(
    ReadText("Tracking Code"),
    ReadText("Description"),
    ReadDouble("Weight"),
    ReadDecimal("Delivery Fee"),
    ReadAddress(),
    ReadText("Destination Country"),
    ReadDecimal("Customs Fee"));

Console.WriteLine();
AddAndReport(center, standard);
AddAndReport(center, express);
AddAndReport(center, international);

Console.WriteLine($"\nDelivery Center: {center.CenterName}\n");
center.PrintAllShipments();

Console.Write("Enter Tracking Code to Search: ");
string searchCode = Console.ReadLine() ?? string.Empty;
Shipment? found = center[searchCode];
if (found is not null)
    found.PrintShipment();
else
    Console.WriteLine("Shipment not found.");

Console.Write("Enter Tracking Code to Remove: ");
string removeCode = Console.ReadLine() ?? string.Empty;
if (center.RemoveShipment(removeCode))
    Console.WriteLine("Shipment Removed Successfully.");
else
    Console.WriteLine("Shipment not found.");

Console.WriteLine("\nRemaining Shipments\n");
center.PrintAllShipments();