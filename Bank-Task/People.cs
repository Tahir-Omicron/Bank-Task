namespace BankTask;

abstract class Person
{
    public Guid Id { get; } = Guid.NewGuid();
    public string Name { get; }
    public string Surname { get; }
    public int Age { get; }
    public decimal Salary { get; }
    public string FullName => Name + " " + Surname;

    protected Person(string name, string surname, int age, decimal salary)
    {
        Name = name;
        Surname = surname;
        Age = age;
        Salary = salary;
    }
}

abstract class Employee : Person
{
    public string Position { get; }

    protected Employee(string name, string surname, int age, string position, decimal salary)
        : base(name, surname, age, salary)
    {
        Position = position;
    }
}

class CEO : Employee
{
    public CEO(string name, string surname, int age, decimal salary)
        : base(name, surname, age, "CEO", salary)
    {
    }

    public void Control()
    {
        Console.WriteLine($"{FullName} bankın işinə nəzarət edir.");
    }

    public void Organize()
    {
        Console.WriteLine($"{FullName} bankın işini təşkil edir.");
    }

    public void MakeMeeting()
    {
        Console.WriteLine($"{FullName} iclas çağırdı.");
    }

    public void DecreasePercentage(Credit credit, decimal percent)
    {
        credit.DecreasePercentage(percent);
    }
}

class Manager : Employee
{
    public Manager(string name, string surname, int age, decimal salary)
        : base(name, surname, age, "Manager", salary)
    {
    }

    public void Organize()
    {
        Console.WriteLine($"{FullName} işçilərin işini təşkil edir.");
    }

    public decimal CalculateSalaries(Worker[] workers)
    {
        decimal total = 0;
        foreach (Worker worker in workers)
            total += worker.Salary;
        return total;
    }
}

class Worker : Employee
{
    private Operation[] operations = new Operation[0];

    public TimeSpan StartTime { get; }
    public TimeSpan EndTime { get; }
    public Operation[] Operations => operations;

    public Worker(string name, string surname, int age, decimal salary,
        TimeSpan startTime, TimeSpan endTime)
        : base(name, surname, age, "Worker", salary)
    {
        StartTime = startTime;
        EndTime = endTime;
    }

    public void AddOperation(Operation operation)
    {
        operations = Bank.AddToArray(operations, operation);
    }
}

class Client : Person
{
    public string LiveAddress { get; }
    public string WorkAddress { get; }

    public Client(string name, string surname, int age, string liveAddress, string workAddress,
        decimal salary) : base(name, surname, age, salary)
    {
        LiveAddress = liveAddress;
        WorkAddress = workAddress;
    }
}

class Operation
{
    public Guid Id { get; } = Guid.NewGuid();
    public string ProcessName { get; }
    public DateTime DateTime { get; } = System.DateTime.Now;

    public Operation(string processName)
    {
        ProcessName = processName;
    }
}
