using Personalregister;

var registry = new EmployeeRegistry();

registry.Add(new Employee("Anna", 32000m));
registry.Add(new Employee("Erik Johansson", 28500.50m));
registry.Add(new Employee("Kalle Karlsson", 25000m));

foreach (var employee in registry.GetAllEmployees())
{
    Console.WriteLine(employee);
}

Console.WriteLine($"Totalt antal anställda: {registry.Count}");
Console.WriteLine($"Total lön: {registry.TotalSalary:N2} kr");
