namespace FrachtProjekt.Models;

public class Flugzeug
{
    public int Id { get; set; }
    public string Modell { get; set; }
    public uint Tragkraft { get; set; }
    public uint Frachtraum_Volumen { get; set; }
    public uint Treibstoff_Kapazität { get; set; }
    public decimal Treibstoff_Verbrauch { get; set; }
    //relationships
    public ICollection<Pilot> Piloten { get; } = new List<Pilot>(); //optional one to many Principal
    
    public ICollection<Flüge>? Frachtflug { get; set; } //optional one to one Principal //Änderung

}