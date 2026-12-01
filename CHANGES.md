# Changes — InvoiceTool bug fix

Delivered: 3 bugs fixed in `Program.cs`. No other behaviour changed.

| # | Symptom the client saw | Cause | Fix |
| --- | --- | --- | --- |
| 1 | The last order line was missing from every invoice | Loop ran to `lines.Count - 1` instead of `lines.Count` | Loop over all lines |
| 2 | The 10% discount always showed 0.00 | `discountPercent / 100` is integer division in C#: `10 / 100 = 0` | Divide with a decimal: `subtotal * discountPercent / 100m` |
| 3 | Crash (`IndexOutOfRangeException`) on files exported from the accounting system | Exported files contain blank lines | Skip blank lines; malformed lines are reported and skipped instead of crashing |

## Result on the sample order

| | Before | After |
| --- | --- | --- |
| Subtotal | 1,308.00 | 2,658.00 |
| Discount (10%) | 0.00 | −265.80 |
| VAT (25%) | 327.00 | 598.05 |
| **Total** | **1,635.00** | **2,990.25** |

The client was under-invoicing by 1,355.25 on this order: one line missing, minus the discount they should have given.

## How to verify
```
cd after
dotnet run                                  # items.csv
dotnet run -- items_from_export.csv         # file with blank lines, no crash
```
