namespace FrachtProjekt.Models;

public static class PilotMethoden
{

    public static bool PilotFliegtBereits(Pilot pilot,Flugzeug flugzeug)
    {
        if (pilot.FlugzeugId == flugzeug.Id)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}