//public class Program
//{
//    public static void Main()
//    {
//        // Using Calculate delegate
//        Calculate calc;

//        calc = MathOperations.Add;
//        Console.WriteLine(calc(10, 5));   // Output: 15

//        calc = MathOperations.Subtract;
//        Console.WriteLine(calc(10, 5));   // Output: 5


//        // Using DiscountStrategy delegate
//        DiscountStrategy discount;

//        discount = DiscountService.FestivalDiscount;
//        Console.WriteLine(discount(1000));  // Output: 800

//        discount = DiscountService.SeasonalDiscount;
//        Console.WriteLine(discount(1000));  // Output: 900

//        discount = DiscountService.NoDiscount;
//        Console.WriteLine(discount(1000));  // Output: 1000
//    }
//}


//public class Program
//{
//    public static void Main()
//    {
//        double original = 1000;

//        // Using different discount strategies
//        Console.WriteLine(PriceDiscountManager.CalculateFinalPrice(original, PriceDiscountManager.FestivalDiscount));
//        Console.WriteLine(PriceDiscountManager.CalculateFinalPrice(original, PriceDiscountManager.SeasonalDiscount));
//        Console.WriteLine(PriceDiscountManager.CalculateFinalPrice(original, PriceDiscountManager.NoDiscount));

//        // Using a lambda expression (30% discount)
//        Console.WriteLine(PriceDiscountManager.CalculateFinalPrice(original, price => price * 0.7));
//    }
//}



//using System;

//public class Program
//{
//    public static void Main()
//    {
//        int[] nums = { 2, 5, 8, 11, 20, 3, 14 };

//        Console.WriteLine("Even Numbers:");
//        NumberProcessor.ProcessNumbers(nums, n => n % 2 == 0);

//        Console.WriteLine("\nNumbers Greater Than 10:");
//        NumberProcessor.ProcessNumbers(nums, n => n > 10);
//    }
//}


//using System;
//using System.Linq;
//using System.Collections.Generic;

//public class Program
//{
//    public static void Main()
//    {

//        // 1. Selecting / Projection

//        List<int> numbers = new List<int> { 1, 2, 3, 4, 5 };

//        var squaredNumbers = numbers.Select(n => n * n);

//        Console.WriteLine("Squared Numbers:");
//        foreach (var n in squaredNumbers)
//            Console.WriteLine(n);


//        // 2. Filtering (Where)

//        List<Book> books = new List<Book>
//        {
//            new Book { Title = "C# Guide", Price = 1500 },
//            new Book { Title = "Math for Beginners", Price = 800 },
//            new Book { Title = "Data Structures", Price = 1200 }
//        };

//        var premiumBooks = books.Where(b => b.Price > 1000);

//        Console.WriteLine("\nPremium Books (Price > 1000):");
//        foreach (var book in premiumBooks)
//            Console.WriteLine($"{book.Title} - Rs. {book.Price}");



//        // 3. Sorting (OrderBy)

//        List<Student> students = new List<Student>
//        {
//            new Student { Name = "Sita" },
//            new Student { Name = "Anil" },
//            new Student { Name = "Bikash" },
//            new Student { Name = "Kiran" }
//        };

//        var sortedStudents = students.OrderBy(s => s.Name);

//        Console.WriteLine("\nStudents Sorted Alphabetically:");
//        foreach (var s in sortedStudents)
//            Console.WriteLine(s.Name);
//    }
//}


//using System;
//using System.Linq;
//using System.Collections.Generic;

//public class ProgramRunner
//{
//    public static void Main()
//    {
//        
//        // 1. Aggregation Operators
//      
//        List<CashierSales> sales = new List<CashierSales>
//        {
//            new CashierSales { CashierName = "Hari", SalesAmount = 5000 },
//            new CashierSales { CashierName = "Sita", SalesAmount = 7000 },
//            new CashierSales { CashierName = "Raju", SalesAmount = 3000 }
//        };

//        int totalCashiers = sales.Count();
//        double totalSales = sales.Sum(s => s.SalesAmount);
//        double highestSale = sales.Max(s => s.SalesAmount);
//        double lowestSale = sales.Min(s => s.SalesAmount);
//        double averageSale = sales.Average(s => s.SalesAmount);

//        Console.WriteLine("=== Aggregation ===");
//        Console.WriteLine($"Total Cashiers: {totalCashiers}");
//        Console.WriteLine($"Total Sales: {totalSales}");
//        Console.WriteLine($"Highest Sale: {highestSale}");
//        Console.WriteLine($"Lowest Sale: {lowestSale}");
//        Console.WriteLine($"Average Sale: {averageSale}");



//       
//        // 2. Quantifier Operators (Any, All)
//      
//        List<Applicant> applicants = new List<Applicant>
//        {
//            new Applicant { Name = "Bibek", Age = 17 },
//            new Applicant { Name = "Rina", Age = 19 },
//            new Applicant { Name = "Sanjay", Age = 22 }
//        };

//        bool anyUnder18 = applicants.Any(a => a.Age < 18);
//        bool allAbove16 = applicants.All(a => a.Age > 16);

//        Console.WriteLine("\n=== Quantifier Operators ===");
//        Console.WriteLine($"Any applicant under 18? {anyUnder18}");
//        Console.WriteLine($"Are all applicants above 16? {allAbove16}");



//    
//        // 3. Element Operators (First, Last, FirstOrDefault)
//     
//        List<Music> songs = new List<Music>
//        {
//            new Music { Title = "Song A", DurationInSeconds = 200 },
//            new Music { Title = "Song B", DurationInSeconds = 260 },
//            new Music { Title = "Song C", DurationInSeconds = 650 },
//            new Music { Title = "Song D", DurationInSeconds = 120 }
//        };

//        var firstSong = songs.First();
//        var lastSong = songs.Last();

//        var firstDurAbove4Min = songs.First(s => s.DurationInSeconds > 240); // above 4 mins
//        var safeSong10min = songs.FirstOrDefault(s => s.DurationInSeconds > 600); // > 10 mins

//        Console.WriteLine("\n=== Element Operators ===");
//        Console.WriteLine($"First Song: {firstSong.Title}");
//        Console.WriteLine($"Last Song: {lastSong.Title}");
//        Console.WriteLine($"First song above 4 mins: {firstDurAbove4Min.Title}");

//        if (safeSong10min != null)
//            Console.WriteLine($"Song longer than 10 mins: {safeSong10min.Title}");
//        else
//            Console.WriteLine("No song longer than 10 minutes (safe result).");
//    }
//}


//using System;
//using System.Linq;
//using System.Collections.Generic;

//public class Program
//{
//    public static void Main()
//    {
//        // Sample data (list of tour bookings)
//        List<TourBooking> bookings = new List<TourBooking>
//        {
//            new TourBooking { CustomerName = "Amit", Destination = "Thailand", Price = 45000, DurationInDay = 5, IsInternational = true },
//            new TourBooking { CustomerName = "Bina", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
//            new TourBooking { CustomerName = "Ramesh", Destination = "Dubai", Price = 60000, DurationInDay = 7, IsInternational = true },
//            new TourBooking { CustomerName = "Sita", Destination = "Lumbini", Price = 12000, DurationInDay = 2, IsInternational = false },
//            new TourBooking { CustomerName = "Hari", Destination = "Chitwan", Price = 9500, DurationInDay = 5, IsInternational = false }
//        };


//        // Filter 1: Tours above Rs. 10,000

//        var highPriceTours = bookings.Where(b => b.Price > 10000);

//        Console.WriteLine("Tours priced above Rs. 10,000:");
//        foreach (var t in highPriceTours)
//            Console.WriteLine($"{t.CustomerName} - {t.Destination} - Rs. {t.Price}");


//        // Filter 2: Tour duration more than 4 days

//        var longTours = bookings.Where(b => b.DurationInDay > 4);

//        Console.WriteLine("\nTours with duration more than 4 days:");
//        foreach (var t in longTours)
//            Console.WriteLine($"{t.CustomerName} - {t.Destination} - {t.DurationInDay} days");
//    }
//}


//using System;
//using System.Linq;
//using System.Collections.Generic;

//public class Program
//{
//    public static void Main()
//    {
//        List<TourBooking> bookings = new List<TourBooking>
//        {
//            new TourBooking { CustomerName = "Amit", Destination = "Thailand", Price = 45000, DurationInDay = 5, IsInternational = true },
//            new TourBooking { CustomerName = "Bina", Destination = "Pokhara", Price = 8000, DurationInDay = 3, IsInternational = false },
//            new TourBooking { CustomerName = "Ramesh", Destination = "Dubai", Price = 60000, DurationInDay = 7, IsInternational = true },
//            new TourBooking { CustomerName = "Sita", Destination = "Lumbini", Price = 12000, DurationInDay = 2, IsInternational = false },
//            new TourBooking { CustomerName = "Hari", Destination = "Chitwan", Price = 9500, DurationInDay = 5, IsInternational = false }
//        };

//        // FILTER tours above 10,000 and duration > 4 days
//        var filteredTours = bookings
//            .Where(b => b.Price > 10000 || b.DurationInDay > 4);

//        // PROJECT (Transform) into a new list
//        var projected = filteredTours
//            .Select(b => new
//            {
//                b.CustomerName,
//                b.Destination,
//                Category = b.IsInternational ? "International" : "Domestic",
//                b.Price
//            });

//        // SORTING:
//        // 1. Domestic first → International
//        // 2. Then sort by price
//        var sortedList = projected
//            .OrderBy(p => p.Category)     // Domestic appears before International
//            .ThenBy(p => p.Price);

//        // DISPLAY CLEAN FORMAT
//        Console.WriteLine("=== FINAL SORTED TOUR LIST ===");
//        foreach (var t in sortedList)
//        {
//            Console.WriteLine(
//                $"Customer: {t.CustomerName} | " +
//                $"Destination: {t.Destination} | " +
//                $"Category: {t.Category} | " +
//                $"Price: Rs. {t.Price}"
//            );
//        }
//    }
//}
