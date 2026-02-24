namespace FrachtProjekt.Models;

public class Flüge
{
    public int ID { get; set; }
    public string Start { get; set; } = null!;
    public string Ziel { get; set; } = null!; 
    public uint Dauer { get; set; }
    //Relationships
    public ICollection<Kunde> Kunden { get; } = new List<Kunde>(); //Optional one-to-many
    
    public int? FlugzeugId { get; set; } //optional one to one Dependent
    public Flugzeug? Flugzeug { get; set; }

    public ICollection<Fracht> Frachten { get; } = new List<Fracht>(); //required one to many
}