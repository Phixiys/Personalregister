using System.Globalization;
using Personalregister;

var registry = new EmployeeRegistry();
bool running = true;

while (running)
{
    ShowMenu();
    string? choice = Console.ReadLine()?.Trim();

    switch (choice)
    {
        case "1":
            AddEmployee(registry);
            break;

        case "2":
            PrintRegistry(registry);
            break;

        case "0":
            running = false;
            break;

        default:
            Console.WriteLine("Ogiltigt val, försök igen.");
            break;
    }

    if (running)
    {
        Console.WriteLine();
        Console.WriteLine("Tryck på valfri tangent för att fortsätta...");
        Console.ReadKey(true);
    }
}

Console.WriteLine("Tack för din tid! Simma lugnt!");

static void ShowMenu()
{
    Console.Clear();
    Console.WriteLine("=== Personalregister ===");
    Console.WriteLine("1. Lägg till en shuno som jobbar här!");
    Console.WriteLine("2. Visa alla skattebetalare!");
    Console.WriteLine("0. Avsluta");
    Console.Write("Välj: ");
}

static void AddEmployee(EmployeeRegistry registry)
{
    Console.WriteLine();
    Console.WriteLine("--- Lägg till anställd ---");

    string name = ReadName();
    decimal salary = ReadSalary();

    var employee = new Employee(name, salary);
    registry.Add(employee);

    Console.WriteLine($"{employee.Name} har lagts till i registret.");
}

static string ReadName()
{
    while (true)
    {
        Console.Write("Namn: ");
        string? input = Console.ReadLine();

        if (!string.IsNullOrWhiteSpace(input))
        {
            return input.Trim();
        }

        Console.WriteLine("Hörru! Du måste ju ange ett namn. Försök igen.");
    }
}

static decimal ReadSalary()
{
    while (true)
    {
        Console.Write("Månadslön (kr): ");
        string? input = Console.ReadLine();

        string normalized = (input ?? "")
            .Replace(" ", "")        // vanligt mellanslag
            .Replace("\u00A0", "")   // hårt mellanslag
            .Replace(',', '.');      // svenskt decimalkomma blir punkt

        bool ok = decimal.TryParse(
            normalized,
            NumberStyles.AllowDecimalPoint,
            CultureInfo.InvariantCulture,
            out decimal salary);

        if (!ok)
        {
            Console.WriteLine("Ange ett giltigt belopp, t.ex. 28500 eller 28500,50.");
            continue;
        }

        if (salary < 0)
        {
            Console.WriteLine("Du kan ju inte betala för att jobba gratis. Försök igen.");
            continue;
        }

        return salary;
    }
}


static void PrintRegistry(EmployeeRegistry registry)
{
    Console.WriteLine();
    Console.WriteLine("--- Personalregister ---");
    Console.WriteLine();

    if (registry.Count == 0)
    {
        Console.WriteLine("Inga Shunos här! Lägg till några först.");
        return;
    }

    string line = new string('-', 35);

    Console.WriteLine($"{"Namn",-20} {"Lön",12}");
    Console.WriteLine(line);

    foreach (Employee employee in registry.GetAllEmployees())
    {
        Console.WriteLine(employee);
    }

    Console.WriteLine(line);
    Console.WriteLine($"Antal anställda: {registry.Count}");
    Console.WriteLine($"{"Total lönesumma:",-20} {registry.TotalSalary,12:N2} kr");
}
