namespace CykelService;

class Program
{
    private static BookingManager manager = new BookingManager();
    static void Main(string[] args)
    {
        ShowCustomerMenu();
    }

    private static void ShowCustomerMenu()
    {
        Console.WriteLine("Välkommen till CykelService!");
        Console.WriteLine("1. Boka service");
        Console.WriteLine("0. Avsluta");
        Console.Write("Välj ett alternativ: ");

        string? choice = Console.ReadLine();
        switch (choice)
        {
            case "1":
                List<Inventoryltem> testServices = new List<Inventoryltem>();
                testServices.Add(new Inventoryltem(2002, "StandardService", "Tjänst", "st", 1400m, 0, 60));
                BookService(testServices);
                break;
            case "0":
                return;
            default:
                Console.WriteLine("Ogiltigt val.");
                break;
        }
    }

    private static void BookService(List<Inventoryltem> services)
    {
        Console.WriteLine("Tillgängliga tjänster:");

        foreach (Inventoryltem service in services)
        {
            Console.WriteLine($"{service.ArticleNumber}. {service.Name} - {service.Price} kr - {service.Duration} min");
         }
        Console.Write("Ange artikelnummer: ");
        if (!int.TryParse(Console.ReadLine(), out int articleNumber))
        {
            Console.WriteLine("Ogiltigt artikelnummer.");
            return;
        }

        Inventoryltem? selectedService = services.Find(item => item.ArticleNumber == articleNumber);
        if (selectedService == null)
        {
            Console.WriteLine("Tjänsten finns inte.");
            return;
        }

        Console.WriteLine($"Du valde {selectedService.Name}.");
            Console.Write("Ange datum (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
               Console.WriteLine("Ogiltigt datum.");
               return;
            }

            List<DateTime> availableTimes = manager.FindAvailableTimes(date, date, selectedService.Duration);
            if (availableTimes.Count == 0)
            {
                Console.WriteLine("Inga lediga tider.");
                return;
            }
            Console.WriteLine("Lediga Tider:");
            for (int i = 0; i < availableTimes.Count; i++)
            {
                Console.WriteLine($"{i+1}. {availableTimes[i]:HH:mm}");
            }
            Console.WriteLine("Välj en tid: ");
            if (!int.TryParse(Console.ReadLine(), out int timeChoice) || timeChoice < 1 ||
                timeChoice > availableTimes.Count)
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            DateTime startTime = availableTimes[timeChoice - 1];
            Console.WriteLine("Ange ditt namn: ");
            string? name = Console.ReadLine();
            
            Console.Write("Ange telefonnummer: ");
            string? phoneNumber = Console.ReadLine();
            
            Console.Write("Ange cykelmodell: ");
            string? modell = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(phoneNumber) ||
                string.IsNullOrWhiteSpace(modell))
            {
                Console.WriteLine("Alla uppgifter måste fyllas i.");
                return;
            }
            
            Console.Write("Är det en elcykel? (ja/nej): ");
            string? electricChoice = Console.ReadLine()?.Trim().ToLower();
            if (electricChoice != "ja" && electricChoice != "nej")
            {
                Console.WriteLine("Ogiltigt val.");
                return;
            }

            bool isElectric = electricChoice == "ja";
            Console.Write("Övriga kommentarer: ");
            string notes = Console.ReadLine() ?? "";

            Customer customer = new Customer(name, phoneNumber);
            Bicycle bicycle = new Bicycle(modell, isElectric);
            Booking booking = new Booking(0, customer, bicycle, startTime, selectedService, notes);
            if (manager.AddBooking(booking))
            {
                Console.WriteLine("Bokningen är bekräftad!");
                Console.WriteLine($"Bokningsnummer: {booking.Bookingld}");
                Console.WriteLine($"Datum: {startTime:yyyy-MM-dd}");
                Console.WriteLine($"Tid:{startTime:HH:mm}");
                Console.WriteLine($"Tjänst:{selectedService.Name}");
            }
            else
                {
                    Console.WriteLine("Tiden är inte tillgänglig.");
                }
            
    }
}