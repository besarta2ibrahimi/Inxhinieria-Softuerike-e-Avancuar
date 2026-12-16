namespace ReservationApp;

public class Seats
{
    private int available;

    public Seats(int capacity)
    {
        available = capacity;
    }

    public bool Available()
    {
        return available > 0;
    }

    public void Take()
    {
        available--;
    }

    public int Count()
    {
        return available;
    }
}