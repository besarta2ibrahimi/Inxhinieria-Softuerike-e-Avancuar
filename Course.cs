namespace ReservationApp;

public class Course
{
    public string Title { get; }
    public int FeeCents { get; }

    public Course(string title, int feeCents)
    {
        Title = title;
        FeeCents = feeCents;
    }
}