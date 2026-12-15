using System;

namespace Personalregister;

public class Employee
{
    public string Name { get; }
    public decimal Salary { get; }

    public Employee(string name, decimal salary)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Det är väl klart du har ett namn. Måste ju veta vad du heter", nameof(name));
        }

        if (salary < 0)
        {
            throw new ArgumentException("Hallå!, Något måste du väl tjäna??", nameof(salary));
        }

        Name = name.Trim();
        Salary = salary;
    }

    public override string ToString()
    {
        return $"Namn: {Name,-20}, Lön: {Salary,12:N2} kr";
    }
}
