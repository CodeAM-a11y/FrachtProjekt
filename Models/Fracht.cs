namespace FrachtProjekt.Models;

public class Fracht
{
    public uint Id { get; set; }
    public uint Gewicht { get; set; }
    public uint Volumen { get; set; }
    //Relationships
    public int FlügeId { get; set; } //required one to many Dependant
    public Flüge? Flüge { get; set; } = null!;
    
    public int? KundeId { get; set; } //optional one to one
    public Kunde? Kunde { get; set; }
    
    public int WarenId { get; set; } //required one to many Dependant
    public Waren? Waren { get; set; }
}