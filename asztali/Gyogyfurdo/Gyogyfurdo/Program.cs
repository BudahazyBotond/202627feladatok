using Gyogyfurdo_lib;

ApiService api = new();
List<DataItem> all = await api.GetAllAsync();
if (all.Any())
{
    Console.WriteLine($"Összesen {all.Where(x=>x.Telepules == "Budapest").ToList().Count} fürdő található Budapesten.");
    Console.Write("Adjon meg egy fürdő sorszámát! ");
    int inputId = int.Parse(Console.ReadLine()!);
    DataItem item = await api.GetByIdAsync(inputId);
    Console.WriteLine($"\n\tNév: {item.Nev}\n\tTelepülés: {item.Telepules}\n\tIrányítószám: {item.Irsz}\n\tMegye: {item.Megye}");
    Console.WriteLine("\nTelepülések ahol legalább kettő gyógyfürdő van:\n");
    foreach(IGrouping<string,DataItem> group in all.GroupBy(x => x.Telepules))
    {
        if(group.Count() >= 2)
        {
            Console.WriteLine($"{group.Key}: {group.Count()}");
        }
    }
}
else
{
    Console.WriteLine("API szerver offline");
}