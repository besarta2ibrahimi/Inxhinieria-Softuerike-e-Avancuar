namespace ReservationApp;

public class Pricing
{
    private readonly Dictionary<string, Policy> plans = new();

    public void Register(string plan, Policy rule)
    {
        plans[plan] = rule;
    }

    public int Price(string plan, int fee)
    {
        return plans[plan].Price(fee);
    }
}