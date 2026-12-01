using Borvidekek.Common;

BorvidekApiHandler api = new("http://localhost:5000/");
CancellationTokenSource cancellationTokenSource = new CancellationTokenSource();

var regions = await api.GetRegionsAsync(cancellationTokenSource.Token);
if (regions == null)
{
    Console.WriteLine("Hiba történt (fut az API?)");
    return;
}

Console.WriteLine("3.a feladat:");
Console.WriteLine($"A borvidékek termőterülete összesen: {regions.Sum(r => r.Termo)} hektár");

Console.WriteLine("3.b feladat:");
Console.Write("Adja meg a borvidék azonosítóját: ");
if (int.TryParse(Console.ReadLine(), out int id))
{
    var region = await api.GetRegionAsync(id, cancellationTokenSource.Token);
    if (region == null)
    {
        Console.WriteLine("Nincs ilyen azonosítójú borvidék.");
    }
    else
    {
        Console.WriteLine($"Borvidék: {region.Borvidek}");
        Console.WriteLine($"Borrégió: {region.Borregio}");
        Console.WriteLine($"Teljes terület: {region.Teljes} ha");
        Console.WriteLine($"Első osztályú terület: {(region.ElsoOsztalyu?.ToString() ?? "nincs adat")}");
        Console.WriteLine($"Termőterület: {region.Termo} ha");
    }
}
else
{
    Console.WriteLine("Az azonosító nem szám.");
}

Console.WriteLine("3.c feladat:");
foreach (var g in regions.GroupBy(r => r.Borregio))
    Console.WriteLine($"{g.Key}: {g.Count()} borvidék");
