namespace Personalregister;

public class EmployeeRegistry
{
    private readonly List<Employee> _employees = new();

    public void Add(Employee employee)
    {
        ArgumentNullException.ThrowIfNull(employee, nameof(employee));
        _employees.Add(employee);
    }

    public IReadOnlyList<Employee> GetAllEmployees()
    {
        return _employees.AsReadOnly();
    }

    public int Count => _employees.Count;

    public decimal TotalSalary => _employees.Sum(e => e.Salary);
}
