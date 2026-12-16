namespace ReservationApp;

public class ReservationService
{
    private readonly Course course;
    private readonly Pricing pricing;
    private readonly Seats seats;
    private readonly Payment payment;
    private readonly MemoryStore store;
    private readonly Sms notifier;

    public ReservationService(
        Course course,
        Pricing pricing,
        Seats seats,
        Payment payment,
        MemoryStore store,
        Sms notifier)
    {
        this.course = course;
        this.pricing = pricing;
        this.seats = seats;
        this.payment = payment;
        this.store = store;
        this.notifier = notifier;
    }

    public string Reserve(Student s)
    {
        if (store.HasStudent(s.Name))
            return "ALREADY_RESERVED";

        if (!seats.Available())
            return "FULL";

        int total = pricing.Price(s.Plan, course.FeeCents);

        if (!payment.Charge(total))
            return "DECLINED";

        Reservation r = new Reservation(
            s.Name,
            course.Title,
            total);

        seats.Take();
        store.Save(r);
        notifier.Send(r);

        return "CONFIRMED";
    }
}