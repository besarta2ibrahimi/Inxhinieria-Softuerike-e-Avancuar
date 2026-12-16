namespace ReservationApp;

public class Payment
{
    public bool Charge(int cents)
    {
        return cents > 0;
    }
}