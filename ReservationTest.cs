namespace ReservationApp;

public static class ReservationTest
{
    public static void Run()
    {
        Course course = new Course("Java Advanced", 10000);

        Pricing pricing = new Pricing();
        pricing.Register("STUDENT", new StudentPolicy());
        pricing.Register("STANDARD", new StandardPolicy());

        Seats seats = new Seats(1);
        Payment payment = new Payment();
        MemoryStore store = new MemoryStore();
        Sms sms = new Sms();

        ReservationService service = new ReservationService(
            course, pricing, seats, payment, store, sms);

        string result1 = service.Reserve(
            new Student("Ana", "STUDENT"));

        string result2 = service.Reserve(
            new Student("Ben", "STANDARD"));

        string result3 = service.Reserve(
            new Student("Ana", "STUDENT"));

        if (result1 != "CONFIRMED")
            throw new Exception("Ana test failed");

        if (result2 != "FULL")
            throw new Exception("Ben test failed");

        if (result3 != "ALREADY_RESERVED")
            throw new Exception("Duplicate test failed");

        if (store.Count() != 1)
            throw new Exception("Store test failed");

        if (sms.Messages.Count != 1)
            throw new Exception("SMS test failed");

        Console.WriteLine("All tests passed!");
        Console.WriteLine("Ana: " + result1);
        Console.WriteLine("Ben: " + result2);
        Console.WriteLine("Ana again: " + result3);
        Console.WriteLine("Reservations: " + store.Count());
    }
}