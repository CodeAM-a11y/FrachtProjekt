namespace FrachtProjekt.Models;

public class Waren
{
    public int Id { get; set; }
    public string Ware { get; set; }
    public uint Gewicht { get; set; }
    //relationships
    public int? KundeId { get; set; } //one to many without Navigation to Principal Dependent
    public Kunde? Kunde { get; set; }
    public ICollection<Fracht> Fracht { get; } = new List<Fracht>();
}