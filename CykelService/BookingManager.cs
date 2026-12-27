namespace CykelService;

public class BookingManager
{
    private List<Booking> Bookings = new List<Booking>();

    public bool IsTimeAvailable(DateTime startTime, int duration)
    {
        if (startTime.DayOfWeek == DayOfWeek.Saturday || startTime.DayOfWeek == DayOfWeek.Sunday)
        {
            return false;
        }

        if (duration <= 0)
        {
            return false;
        }
        DateTime endTime = startTime.AddMinutes(duration);
        if (startTime < startTime.Date.AddHours(8) || endTime > startTime.Date.AddHours(17))
        {
            return false;
        }

        if (startTime.Minute != 0 && startTime.Minute != 30)
        {
            return false;
        }

        foreach (Booking booking in Bookings)
        {
            DateTime bookingEndTime = booking.StartTime.AddMinutes(booking.Service.Duration);
            if (startTime < bookingEndTime && endTime > booking.StartTime)
            {
                return false;
            }
        }
        return true;
    }

    public bool AddBooking(Booking booking)
    {
        if (!IsTimeAvailable(booking.StartTime, booking.Service.Duration))
        {
            return false;
        }
        Bookings.Add(booking);
        return true;
    }
}