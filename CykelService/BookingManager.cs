using System.Text;

namespace CykelService;

public class BookingManager
{
    private List<Booking> Bookings = new List<Booking>();
    private int nextBookingld = 1;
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
        booking.Bookingld = nextBookingld++;
        Bookings.Add(booking);
        return true;
    }

    public List<DateTime> FindAvailableTimes(DateTime startDate, DateTime endDate, int duration)
    {
        List<DateTime> availableTimes = new List<DateTime>();
        
        for (DateTime day = startDate.Date; day <= endDate.Date; day = day.AddDays(1))
        for (DateTime time = day.AddHours(8); time < day.AddHours(17); time = time.AddMinutes(30))
        {
            if (IsTimeAvailable(time, duration))
            {
                availableTimes.Add(time);
            }
        }
        return availableTimes;
    }

    public List<Booking> GetBookings()
    {
        return new List<Booking>(Bookings);
    }

    public bool RemoveBooking(int bookingld)
    {
        Booking? booking = Bookings.Find(b => b.Bookingld == bookingld);
        if (booking == null)
        {
            return false;
        }

        Bookings.Remove(booking);
        return true;
    }

    public bool UpdateBooking(int bookingld, DateTime newStartTime)
    {
        Booking? booking = Bookings.Find(b => b.Bookingld == bookingld);
        if (booking == null)
        {
            return false;
        }

        Bookings.Remove(booking);
        if (!IsTimeAvailable(newStartTime, booking.Service.Duration))
        {
            Bookings.Add(booking);
            return false;
        }

        booking.StartTime = newStartTime;
        Bookings.Add(booking);

        return true;
    }
}