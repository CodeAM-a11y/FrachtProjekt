using System.ComponentModel.DataAnnotations;

namespace FrachtProjekt.Models;

public class Pilot
{
    public int Id { get; set; }
    public string Vorname { get; set; }
    public string Nachname { get; set; }
    [DataType(DataType.Date)]
    public DateOnly Gerburtsdatum { get; set; }
    public uint Berufserfahrung { get; set; }
    //Relationships:
    public int? FlugzeugId { get; set; } 
    public Flugzeug? Flugzeug { get; set; } //optional one to many dependent
}