namespace BankTask;

class Credit
{
    public Guid Id { get; } = Guid.NewGuid();
    public Client Client { get; }
    public decimal Amount { get; }
    public decimal Percent { get; private set; }
    public int Months { get; }
    public decimal Paid { get; private set; }
    public decimal Remaining => Amount + CalculatePercent() - Paid;

    public Credit(Client client, decimal amount, decimal percent, int months)
    {
        if (amount <= 0 || decimal.Round(amount, 2) != amount)
            throw new ArgumentException("Kredit məbləği müsbət olmalı və maksimum iki onluq rəqəm daşımalıdır.");
        if (percent < 0 || percent > 100 || months <= 0)
            throw new ArgumentException("Faiz 0–100 aralığında, müddət isə müsbət olmalıdır.");

        Client = client;
        Amount = amount;
        Percent = percent;
        Months = months;
    }

    public decimal CalculatePercent()
    {
        return decimal.Round(Amount * (Percent / 100), 2);
    }

    public decimal Payment(decimal money)
    {
        if (money <= 0 || decimal.Round(money, 2) != money)
            throw new ArgumentException("Ödənişi müsbət məbləğ kimi, maksimum iki onluq rəqəmlə yaz.");

        decimal accepted = money;
        if (accepted > Remaining)
            accepted = Remaining;
        Paid += accepted;
        return accepted;
    }

    public void DecreasePercentage(decimal percent)
    {
        if (Paid > 0)
            throw new InvalidOperationException("Ödəniş edilən kreditin faizini dəyişmək olmur.");
        if (percent <= 0 || percent > Percent)
            throw new ArgumentException("Endirim müsbət olmalı və kreditin faizindən çox olmamalıdır.");

        Percent -= percent;
    }

    public override string ToString()
    {
        decimal monthlyPayment = (Amount + CalculatePercent()) / Months;
        return $"{Client.FullName} | Kredit {Amount:F2} AZN, faiz {Percent}%, müddət {Months} ay\n" +
            $"Aylıq təxminən {monthlyPayment:F2} AZN, ödənilib {Paid:F2} AZN, qalıq {Remaining:F2} AZN";
    }
}

class Bank
{
    private Credit[] credits = new Credit[0];

    public string Name { get; }
    public decimal Budget { get; private set; }
    public decimal Profit { get; private set; }
    public CEO CEO { get; }
    public Worker[] Workers { get; }
    public Manager[] Managers { get; }
    public Client[] Clients { get; }

    public Bank(string name, decimal budget, CEO ceo, Worker[] workers, Manager[] managers, Client[] clients)
    {
        Name = name;
        Budget = budget;
        CEO = ceo;
        Workers = workers;
        Managers = managers;
        Clients = clients;
    }

    public Credit GiveCredit(Client client, decimal amount, decimal percent, int months)
    {
        if (FindActiveCredit(client) != null)
            throw new InvalidOperationException("Bu müştərinin açıq krediti var.");
        if (amount > Budget)
            throw new InvalidOperationException("Bankın büdcəsində kifayət qədər pul yoxdur.");

        Credit credit = new Credit(client, amount, percent, months);
        credits = AddToArray(credits, credit);
        Budget -= amount;
        return credit;
    }

    public Credit? FindActiveCredit(Client client)
    {
        foreach (Credit credit in credits)
        {
            if (credit.Client.Id == client.Id && credit.Remaining > 0)
                return credit;
        }
        return null;
    }

    public decimal PayCredit(Client client, decimal money)
    {
        Credit? credit = FindActiveCredit(client);
        if (credit == null)
            throw new InvalidOperationException("Bu müştərinin açıq krediti yoxdur.");

        decimal accepted = credit.Payment(money);
        Budget += accepted;
        CalculateProfit();
        return accepted;
    }

    public decimal CalculateProfit()
    {
        decimal total = 0;
        foreach (Credit credit in credits)
        {
            if (credit.Paid > credit.Amount)
                total += credit.Paid - credit.Amount;
        }
        Profit = total;
        return Profit;
    }

    public void ShowClientCredit(string fullName)
    {
        string searchName = fullName.Trim().ToLower();
        bool found = false;
        foreach (Credit credit in credits)
        {
            if (credit.Client.FullName.ToLower() == searchName)
            {
                Console.WriteLine(credit);
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("Bu adla kredit tapılmadı.");
    }

    public void ShowAllCredit()
    {
        if (credits.Length == 0)
            Console.WriteLine("Kredit yoxdur.");

        foreach (Credit credit in credits)
            Console.WriteLine(credit);
    }

    internal static T[] AddToArray<T>(T[] items, T item)
    {
        T[] result = new T[items.Length + 1];
        for (int i = 0; i < items.Length; i++)
            result[i] = items[i];
        result[items.Length] = item;
        return result;
    }
}
