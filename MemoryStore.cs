
namespace ReservationApp;

public class MemoryStore
{
    private readonly List<Reservation> rows = new();

    public void Save(Reservation r)
    {
        rows.Add(r);
    }

    public int Count()
    {
        return rows.Count;
    }

    public bool HasStudent(string student)
    {
        return rows.Exists(r => r.Student == student);
    }
}
