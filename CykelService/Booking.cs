namespace CykelService;

public class Booking
{
    public int Bookingld { get; set; }
    public Customer Customer { get; set; }
    public Bicycle Bicycle { get; set; }
    public DateTime StartTime { get; set; }
    public Inventoryltem Service { get; set; }
    public bool IsCompleted { get; set; }
    public string Notes { get; set; }

    public Booking(int bookingld, Customer customer, Bicycle bicycle, DateTime startTime, Inventoryltem service, string notes)
    {
        Bookingld = bookingld;
        Customer = customer;
        Bicycle = bicycle;
        StartTime = startTime;
        Service = service;
        Notes = notes;
    }
}