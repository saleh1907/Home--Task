namespace Home__Task;

public class Bank
{
    public double Balance { get; private set; }
    public List<string> Transactions { get; private set; }

    public Bank(double balance)
    {
        Balance = balance;
        Transactions = new List<string>();
    }

    public bool Pay(double amount, string reason)
    {
        if (Balance >= amount)
        {
            Balance -= amount;
            Transactions.Add($"- {amount} AZN cıxıldı ({reason})");
            return true;
        }
        else
        {
            Console.WriteLine(" Bank balansı catmır!");
            return false;
        }
    }

    public void Receive(double amount, string reason)
    {
        Balance += amount;
        Transactions.Add($"+ {amount} AZN daxil oldu ({reason})");
    }

    public void ShowAccount()
    {
        Console.WriteLine($" Bank balansı: {Balance} AZN");
    }

    public void ShowTransactions()
    {
        Console.WriteLine("\n Emeliyyatlar:");
        if (Transactions.Count == 0)
        {
            Console.WriteLine("Hec bir emeliyyat yoxdur.");
            return;
        }

        foreach (var t in Transactions)
            Console.WriteLine(t);
    }
}
