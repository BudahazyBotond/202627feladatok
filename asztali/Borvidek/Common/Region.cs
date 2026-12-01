namespace Borvidekek.Common;

/// <summary>Egy borvidék adatai (a borvidek.csv egy sora).</summary>
public class Region
{
    public int Id { get; set; }
    public string Borvidek { get; set; } = "";
    public string Borregio { get; set; } = "";
    public double Teljes { get; set; }
    /// <summary>Nem minden területnél adott, ezért nullable.</summary>
    public double? ElsoOsztalyu { get; set; }
    public double Termo { get; set; }
}
