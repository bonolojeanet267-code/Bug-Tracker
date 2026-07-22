using BugTracker.Services;

BugService bugService = new BugService();

bool running = true;

while (running)
{
    Console.Clear();

    Console.WriteLine("BUG TRACKER");
    Console.WriteLine("1. Report Bug");
    Console.WriteLine("2. View Bugs");
    Console.WriteLine("3. Search Bug");
    Console.WriteLine("4. Update Bug");
    Console.WriteLine("5. Delete Bug");
    Console.WriteLine("6. Exit");

    String choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Clear();
            bugService.ReportBug();
            break;

        case "2":
            Console.Clear();
            bugService.ViewBugs();
            break;

        case "3":
            Console.Clear();
            bugService.SearchBug();
            break;

        case "4":
            Console.Clear();
            bugService.UpdateBug();
            break;

        case "5":
            Console.Clear();
            bugService.DeleteBug();
            break;

        case "6":
            running = false;
            break;

        default:
            Console.WriteLine("Invalid option.");
            break;
    }
    if (running)
    {
        Console.WriteLine("\nPress any key to return to the menu");
        Console.ReadKey();
    }
}

bugService.ReportBug();
