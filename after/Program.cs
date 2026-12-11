using System.Globalization;

// Invoice tool: reads order lines from a CSV file and prints an invoice with discount and VAT.
// Usage: dotnet run -- [items.csv]

var path = args.Length > 0 ? args[0] : "items.csv";
var lines = File.ReadAllLines(path).Skip(1).ToList();

var items = new List<(string Description, int Quantity, decimal UnitPrice)>();
for (int i = 0; i < lines.Count; i++) // FIX 1: was "lines.Count - 1", which dropped the last order line
{
    if (string.IsNullOrWhiteSpace(lines[i])) continue; // FIX 3: blank lines in exported files crashed the tool

    var parts = lines[i].Split(';');
    if (parts.Length < 3
        || !int.TryParse(parts[1], out var quantity)
        || !decimal.TryParse(parts[2], NumberStyles.Number, CultureInfo.InvariantCulture, out var unitPrice))
    {
        Console.Error.WriteLine($"Skipping malformed line {i + 2}: \"{lines[i]}\"");
        continue;
    }
    items.Add((parts[0], quantity, unitPrice));
}

int discountPercent = 10;
const decimal VatRate = 0.25m;

decimal subtotal = items.Sum(item => item.Quantity * item.UnitPrice);
decimal discount = subtotal * discountPercent / 100m; // FIX 2: "discountPercent / 100" was integer division, always 0
decimal afterDiscount = subtotal - discount;
decimal vat = afterDiscount * VatRate;
decimal total = afterDiscount + vat;

Console.WriteLine("INVOICE");
Console.WriteLine(new string('-', 52));
foreach (var item in items)
    Console.WriteLine($"{item.Description,-24}{item.Quantity,5} x {item.UnitPrice,8:N2} = {item.Quantity * item.UnitPrice,9:N2}");
Console.WriteLine(new string('-', 52));
Console.WriteLine($"{"Subtotal",-42}{subtotal,10:N2}");
Console.WriteLine($"{$"Discount ({discountPercent}%)",-42}{-discount,10:N2}");
Console.WriteLine($"{"VAT (25%)",-42}{vat,10:N2}");
Console.WriteLine($"{"TOTAL",-42}{total,10:N2}");
