namespace ReservationApp;

public class Sms
{
    public List<string> Messages { get; } = new();

    public void Send(Reservation r)
    {
        Messages.Add(
            "Përshëndetje " + r.Student +
            ", u konfirmua " + r.Course +
            " për " + (r.Cents / 100.0) + " euro."
        );
    }
}