using System.Globalization;
using Borvidekek.Common;

namespace Borvidekek.Api;

public class RegionRepository
{
    private readonly List<Region> _regions = new();
    private readonly object _lock = new();

    public RegionRepository(string csvPath)
    {
        foreach (var line in File.ReadAllLines(csvPath).Skip(1)) // fejléc kihagyása
        {
            if (string.IsNullOrWhiteSpace(line)) continue;
            var p = line.Split(';');
            _regions.Add(new Region
            {
                Id = int.Parse(p[0]),
                Borvidek = p[1],
                Borregio = p[2],
                Teljes = double.Parse(p[3], CultureInfo.InvariantCulture),
                ElsoOsztalyu = string.IsNullOrWhiteSpace(p[4])
                    ? null
                    : double.Parse(p[4], CultureInfo.InvariantCulture),
                Termo = double.Parse(p[5], CultureInfo.InvariantCulture)
            });
        }
    }

    public List<Region> GetAll()
    {
        lock (_lock) return _regions.ToList();
    }

    public Region? GetById(int id)
    {
        lock (_lock) return _regions.FirstOrDefault(r => r.Id == id);
    }

    public bool Add(Region region)
    {
        lock (_lock)
        {
            if (_regions.Any(r => r.Id == region.Id)) return false;
            _regions.Add(region);
            return true;
        }
    }
}
