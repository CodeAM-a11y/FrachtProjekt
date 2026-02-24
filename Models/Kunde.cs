namespace FrachtProjekt.Models;

public class Kunde
{
    public int Id { get; set; }
    public string Kundenname { get; set; }
    public string Herstellungs_Ort { get; set; }
    //relationships
    public Fracht? Fracht { get; set; } //optional one to one Principal

    public ICollection<Waren> Waren { get; } = new List<Waren>(); //one to many without navigation to Principal
}