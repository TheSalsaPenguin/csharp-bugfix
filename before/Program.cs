using System.Globalization;

// Invoice tool: reads order lines from a CSV file and prints an invoice with discount and VAT.
// Usage: dotnet run -- [items.csv]

var path = args.Length > 0 ? args[0] : "items.csv";
var lines = File.ReadAllLines(path).Skip(1).ToList();

var items = new List<(string Description, int Quantity, decimal UnitPrice)>();
for (int i = 0; i < lines.Count - 1; i++)
{
    var parts = lines[i].Split(';');
    items.Add((parts[0], int.Parse(parts[1]), decimal.Parse(parts[2], CultureInfo.InvariantCulture)));
}

int discountPercent = 10;
const decimal VatRate = 0.25m;

decimal subtotal = items.Sum(item => item.Quantity * item.UnitPrice);
decimal discount = subtotal * (discountPercent / 100);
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
