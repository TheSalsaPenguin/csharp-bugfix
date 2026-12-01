# C# bug fix: invoice tool

An example of a typical small bug-fix job: a company's in-house invoice tool (C# / .NET) prints wrong totals and sometimes crashes. Their original developer has left.

- `before/`: the code as received, with 3 bugs
- `after/`: the fixed code, each fix marked with a `// FIX` comment
- [`CHANGES.md`](CHANGES.md): the delivery note the client receives, covering what was wrong, why, and what changed

```
cd before && dotnet run      # wrong total: 1,635.00
cd after  && dotnet run      # correct total: 2,990.25
```

Requires the [.NET SDK](https://dotnet.microsoft.com/download).

**Har I et program, der skal rettes?** Op til 3 fejl eller 1 lille ny funktion, fast pris 2.500 kr. [Skriv til mig](mailto:johanasgerpryds@gmail.com) · 30 25 35 93 · Kolding
