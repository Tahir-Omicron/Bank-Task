namespace BankTask;

class Program
{
    static void Main()
    {
        CEO ceo = new CEO("Rauf", "Əliyev", 45, 4000);
        Manager manager = new Manager("Nigar", "Məmmədova", 34, 2200);
        Worker worker = new Worker("Murad", "Həsənov", 26, 1200,
            new TimeSpan(9, 0, 0), new TimeSpan(18, 0, 0));
        Client[] clients =
        {
            new Client("Aysel", "Əliyeva", 28, "Bakı", "Nərimanov", 1300),
            new Client("Elvin", "Hüseynov", 32, "Sumqayıt", "Bakı", 1600)
        };
        Bank bank = new Bank("Step Bank", 10000, ceo, new[] { worker }, new[] { manager }, clients);

        while (true)
        {
            Console.WriteLine($"\n{bank.Name}");
            Console.WriteLine("1. Kredit ver");
            Console.WriteLine("2. Müştərinin kreditlərinə bax");
            Console.WriteLine("3. Kredit ödə");
            Console.WriteLine("4. Bütün kreditlərə bax");
            Console.WriteLine("5. Büdcə və mənfəət");
            Console.WriteLine("6. Kredit faizini azalt");
            Console.WriteLine("7. İşçilər və əməliyyatlar");
            Console.WriteLine("0. Çıxış");
            Console.Write("Seçim: ");
            string? choice = Console.ReadLine();
            if (choice == null || choice == "0")
                return;

            try
            {
                switch (choice)
                {
                    case "1":
                    case "2":
                    case "3":
                    case "6":
                        ManageCredit(bank, worker, choice);
                        break;
                    case "4":
                        bank.ShowAllCredit();
                        break;
                    case "5":
                        Console.WriteLine($"Büdcə {bank.Budget:F2} AZN");
                        Console.WriteLine($"Mənfəət {bank.CalculateProfit():F2} AZN");
                        break;
                    case "7":
                        ShowEmployees(bank);
                        break;
                    default:
                        Console.WriteLine("Belə seçim yoxdur.");
                        break;
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }

    static void ManageCredit(Bank bank, Worker worker, string choice)
    {
        for (int i = 0; i < bank.Clients.Length; i++)
            Console.WriteLine($"{i + 1}. {bank.Clients[i].FullName}");
        Console.Write("Müştərinin nömrəsi: ");
        if (!int.TryParse(Console.ReadLine(), out int number) ||
            number < 1 || number > bank.Clients.Length)
        {
            Console.WriteLine("Müştərinin nömrəsini düzgün yaz.");
            return;
        }

        Client client = bank.Clients[number - 1];
        switch (choice)
        {
            case "1":
                decimal amount = ReadMoney("Kredit məbləği: ");
                decimal percent = ReadMoney("Kreditin faizi: ");
                Console.Write("Müddət (ay): ");
                if (!int.TryParse(Console.ReadLine(), out int months))
                    throw new ArgumentException("Müddəti tam ədəd kimi yaz.");

                Credit credit = bank.GiveCredit(client, amount, percent, months);
                worker.AddOperation(new Operation($"{client.FullName} üçün kredit verildi."));
                Console.WriteLine(credit);
                break;
            case "2":
                bank.ShowClientCredit(client.FullName);
                break;
            case "3":
                decimal money = ReadMoney("Ödəniş məbləği: ");
                decimal accepted = bank.PayCredit(client, money);
                worker.AddOperation(new Operation($"{client.FullName} kredit ödənişi etdi."));
                Console.WriteLine($"Qəbul olunan ödəniş {accepted:F2} AZN");
                if (money > accepted)
                    Console.WriteLine($"Qaytarılan məbləğ {money - accepted:F2} AZN");
                break;
            case "6":
                Credit? activeCredit = bank.FindActiveCredit(client);
                if (activeCredit == null)
                    throw new InvalidOperationException("Bu müştərinin açıq krediti yoxdur.");

                bank.CEO.DecreasePercentage(activeCredit, ReadMoney("Endirim (faiz bəndi): "));
                worker.AddOperation(new Operation($"{client.FullName} üçün kredit faizi azaldıldı."));
                Console.WriteLine($"Yeni faiz {activeCredit.Percent}%");
                break;
        }
    }

    static decimal ReadMoney(string message)
    {
        Console.Write(message);
        if (!decimal.TryParse(Console.ReadLine(), out decimal value))
            throw new ArgumentException("Məbləği rəqəmlə yaz.");

        return value;
    }

    static void ShowEmployees(Bank bank)
    {
        bank.CEO.Control();
        bank.CEO.Organize();
        bank.CEO.MakeMeeting();
        foreach (Manager manager in bank.Managers)
        {
            manager.Organize();
            Console.WriteLine($"İşçilərin ümumi maaşı {manager.CalculateSalaries(bank.Workers):F2} AZN");
        }
        foreach (Worker worker in bank.Workers)
        {
            Console.WriteLine($"{worker.FullName} | İş vaxtı {worker.StartTime:hh\\:mm}–{worker.EndTime:hh\\:mm}");
            foreach (Operation operation in worker.Operations)
                Console.WriteLine($"{operation.DateTime:dd.MM.yyyy HH:mm} {operation.ProcessName}");
        }
    }
}
