using System;

// ==================== Main Program ====================
Console.WriteLine("Enter Delivery Center Name:");
string centerName = Console.ReadLine() ?? "Default Center";
DeliveryCenter center = new DeliveryCenter(centerName);

// 1. Standard Shipment
Console.WriteLine("\n--- Enter Standard Shipment Details ---");
Console.Write("Tracking Code: ");
string sCode = Console.ReadLine() ?? "SH001";
Console.Write("Description: ");
string sDesc = Console.ReadLine() ?? "Item";
Console.Write("Weight (KG): ");
decimal sWeight = decimal.Parse(Console.ReadLine() ?? "1");
Console.Write("Delivery Fee: ");
decimal sFee = decimal.Parse(Console.ReadLine() ?? "50");
Console.Write("City: ");
string sCity = Console.ReadLine() ?? "Cairo";
Console.Write("Street: ");
string sStreet = Console.ReadLine() ?? "Main St";

StandardShipment standardShipment = new StandardShipment(
    sCode, sDesc, sWeight, sFee, new DeliveryAddress(sCity, sStreet)
);
center.AddShipment(standardShipment);

// 2. Express Shipment
Console.WriteLine("\n--- Enter Express Shipment Details ---");
Console.Write("Tracking Code: ");
string eCode = Console.ReadLine() ?? "SH002";
Console.Write("Description: ");
string eDesc = Console.ReadLine() ?? "Item";
Console.Write("Weight (KG): ");
decimal eWeight = decimal.Parse(Console.ReadLine() ?? "1");
Console.Write("Delivery Fee: ");
decimal eFee = decimal.Parse(Console.ReadLine() ?? "50");
Console.Write("Extra Fee: ");
decimal eExtra = decimal.Parse(Console.ReadLine() ?? "20");
Console.Write("City: ");
string eCity = Console.ReadLine() ?? "Cairo";
Console.Write("Street: ");
string eStreet = Console.ReadLine() ?? "Main St";

ExpressShipment expressShipment = new ExpressShipment(
    eCode, eDesc, eWeight, eFee, new DeliveryAddress(eCity, eStreet), eExtra
);
center.AddShipment(expressShipment);

// 3. International Shipment
Console.WriteLine("\n--- Enter International Shipment Details ---");
Console.Write("Tracking Code: ");
string iCode = Console.ReadLine() ?? "SH003";
Console.Write("Description: ");
string iDesc = Console.ReadLine() ?? "Item";
Console.Write("Weight (KG): ");
decimal iWeight = decimal.Parse(Console.ReadLine() ?? "1");
Console.Write("Delivery Fee: ");
decimal iFee = decimal.Parse(Console.ReadLine() ?? "100");
Console.Write("Destination Country: ");
string iCountry = Console.ReadLine() ?? "Germany";
Console.Write("Customs Fee: ");
decimal iCustoms = decimal.Parse(Console.ReadLine() ?? "50");
Console.Write("City: ");
string iCity = Console.ReadLine() ?? "Berlin";
Console.Write("Street: ");
string iStreet = Console.ReadLine() ?? "Main St";

InternationalShipment intlShipment = new InternationalShipment(
    iCode, iDesc, iWeight, iFee, new DeliveryAddress(iCity, iStreet), iCountry, iCustoms
);
center.AddShipment(intlShipment);

// Print All Shipments
center.PrintAllShipments();

// Search using Tracking Code Indexer
Console.WriteLine("\nEnter Tracking Code to Search:");
string searchCode = Console.ReadLine() ?? "";
Shipment? found = center[searchCode];
if (found != null)
{
    Console.WriteLine($"Found Shipment: {found.Description} - Estimated Cost: {found.EstimatedCost} EGP");
}
else
{
    Console.WriteLine("Shipment not found.");
}

// Remove Shipment
Console.WriteLine("\nEnter Tracking Code to Remove:");
string removeCode = Console.ReadLine() ?? "";
if (center.RemoveShipment(removeCode))
{
    Console.WriteLine("Shipment Removed Successfully.");
}
else
{
    Console.WriteLine("Shipment Not Found.");
}

// Print Remaining Shipments
Console.WriteLine("==========================================");
Console.WriteLine("Remaining Shipments");
Console.WriteLine("==========================================");
for (int i = 0; i < center.Count; i++)
{
    Console.WriteLine($"Tracking Code: {center[i]?.TrackingCode}");
}

// ==================== Struct & Classes ====================

public struct DeliveryAddress
{
    public string City { get; set; }
    public string Street { get; set; }

    public DeliveryAddress(string city, string street)
    {
        City = city;
        Street = street;
    }

    public override string ToString() => $"{Street}, {City}";
}

public class Shipment
{
    private string _trackingCode = string.Empty;
    private string _description = string.Empty;
    private decimal _weight;
    private decimal _deliveryFee;

    public string TrackingCode
    {
        get => _trackingCode;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Tracking code cannot be empty.");
            _trackingCode = value;
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Description cannot be empty.");
            _description = value;
        }
    }

    public decimal Weight
    {
        get => _weight;
        set
        {
            if (value <= 0)
                throw new ArgumentException("Weight must be greater than 0.");
            _weight = value;
        }
    }

    public decimal DeliveryFee
    {
        get => _deliveryFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("Delivery fee cannot be negative.");
            _deliveryFee = value;
        }
    }

    public DeliveryAddress Destination { get; set; }

    public virtual decimal EstimatedCost => DeliveryFee + (Weight * 5);

    public Shipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
    {
        TrackingCode = trackingCode;
        Description = description;
        Weight = weight;
        DeliveryFee = deliveryFee;
        Destination = destination;
    }

    public Shipment(string trackingCode, string description, decimal weight)
        : this(trackingCode, description, weight, 50m, new DeliveryAddress("Unknown", "Unknown"))
    {
    }

    public void UpdateDeliveryFee(decimal newFee)
    {
        DeliveryFee = newFee;
    }

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code  : {TrackingCode}");
        Console.WriteLine($"Description    : {Description}");
        Console.WriteLine($"Weight         : {Weight} KG");
        Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
    }
}

public class StandardShipment : Shipment
{
    public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment");
        base.PrintShipment();
    }
}

public class ExpressShipment : Shipment
{
    private decimal _extraFee;

    public decimal ExtraFee
    {
        get => _extraFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("ExtraFee must be greater than or equal to 0.");
            _extraFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

    public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        ExtraFee = extraFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment");
        Console.WriteLine($"Tracking Code  : {TrackingCode}");
        Console.WriteLine($"Description    : {Description}");
        Console.WriteLine($"Weight         : {Weight} KG");
        Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");
        Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
        Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
    }
}

public class InternationalShipment : Shipment
{
    private string _destinationCountry = string.Empty;
    private decimal _customsFee;

    public string DestinationCountry
    {
        get => _destinationCountry;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("DestinationCountry cannot be null, empty, or whitespace.");
            _destinationCountry = value;
        }
    }

    public decimal CustomsFee
    {
        get => _customsFee;
        set
        {
            if (value < 0)
                throw new ArgumentException("CustomsFee must be greater than or equal to 0.");
            _customsFee = value;
        }
    }

    public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

    public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
        : base(trackingCode, description, weight, deliveryFee, destination)
    {
        DestinationCountry = destinationCountry;
        CustomsFee = customsFee;
    }

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment");
        Console.WriteLine($"Tracking Code       : {TrackingCode}");
        Console.WriteLine($"Description         : {Description}");
        Console.WriteLine($"Weight              : {Weight} KG");
        Console.WriteLine($"Delivery Fee        : {DeliveryFee} EGP");
        Console.WriteLine($"Destination Country : {DestinationCountry}");
        Console.WriteLine($"Customs Fee         : {CustomsFee} EGP");
        Console.WriteLine($"Estimated Cost      : {EstimatedCost} EGP");
    }
}

public class DeliveryCenter
{
    public string CenterName { get; set; }
    private Shipment?[] _shipments = new Shipment?[20];
    private int _count = 0;

    public int Count => _count;

    public DeliveryCenter(string centerName)
    {
        CenterName = centerName;
    }

    // Indexer by integer index
    public Shipment? this[int index]
    {
        get => (index >= 0 && index < _count) ? _shipments[index] : null;
    }

    // Indexer by Tracking Code
    public Shipment? this[string trackingCode]
    {
        get
        {
            for (int i = 0; i < _count; i++)
            {
                if (_shipments[i]?.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase) == true)
                {
                    return _shipments[i];
                }
            }
            return null;
        }
    }

    public bool AddShipment(Shipment shipment)
    {
        if (_count >= _shipments.Length)
        {
            Console.WriteLine("Delivery center is full.");
            return false;
        }

        _shipments[_count++] = shipment;
        Console.WriteLine("Shipment Added Successfully.");
        return true;
    }

    public bool RemoveShipment(string trackingCode)
    {
        for (int i = 0; i < _count; i++)
        {
            if (_shipments[i]?.TrackingCode.Equals(trackingCode, StringComparison.OrdinalIgnoreCase) == true)
            {
                for (int j = i; j < _count - 1; j++)
                {
                    _shipments[j] = _shipments[j + 1];
                }
                _shipments[--_count] = null;
                return true;
            }
        }
        return false;
    }

    public void PrintAllShipments()
    {
        Console.WriteLine("==========================================");
        Console.WriteLine($"Delivery Center: {CenterName}");
        Console.WriteLine("==========================================");

        for (int i = 0; i < _count; i++)
        {
            _shipments[i]?.PrintShipment();
            Console.WriteLine("------------------------------------------");
        }
    }
}
```[cite: 13, 14, 15, 16, 17, 18, 19]

* *ملاحظة عند الرفع على Route:**لا تنسَ حذف مجلدات `bin` و `obj` و `.vs` قبل رفع فولدر المشروع لـ GitHub لضمان قبول الرفع بسرعة.