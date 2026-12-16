namespace ReservationApp;

public interface Policy
{
    int Price(int fee);
}

public class StudentPolicy : Policy
{
    public int Price(int fee)
    {
        return fee * 90 / 100;
    }
}

public class StandardPolicy : Policy
{
    public int Price(int fee)
    {
        return fee;
    }
}