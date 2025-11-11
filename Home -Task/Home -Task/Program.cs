namespace Home__Task;

public class Program
{
    static void Main(string[] args)
    {
        Bank bank = new Bank(10000);
        CarSaleSystem saleSystem = new CarSaleSystem(bank);
        RentSystem rentSystem = new RentSystem(bank);

        while (true)
        {
            Console.WriteLine(" Esas Menyu ");
            Console.WriteLine("1. Car Sale");
            Console.WriteLine("2. Rent a Car");
            Console.WriteLine("3. Bank");
            Console.WriteLine("0. Exit");
            Console.Write("Secim: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    CarSaleMenu(saleSystem);
                    break;
                case "2":
                    RentMenu(rentSystem);
                    break;
                case "3":
                    BankMenu(bank);
                    break;
                case "0":
                    Console.WriteLine(" Proqram bitdi");
                    return;
                default:
                    Console.WriteLine("Yanlıs secim");
                    break;
            }
        }
    }

    static void CarSaleMenu(CarSaleSystem saleSystem)
    {
        while (true)
        {
            Console.WriteLine(" Car Sale Menyu");
            Console.WriteLine("1. Masın Elave et");
            Console.WriteLine("2. Masınlara Bax");
            Console.WriteLine("3. Masın Sil");
            Console.WriteLine("4. Masın Sat");
            Console.WriteLine("0. Geri");
            Console.Write("Secim ");
            string ch = Console.ReadLine();

            switch (ch)
            {
                case "1": saleSystem.AddCar(); break;
                case "2": saleSystem.ShowCars(); break;
                case "3": saleSystem.DeleteCar(); break;
                case "4": saleSystem.SellCar(); break;
                case "0": return;
                default: Console.WriteLine("Yanlıs secim"); break;
            }
        }
    }

    static void RentMenu(RentSystem rentSystem)
    {
        while (true)
        {
            Console.WriteLine(" Rent a Car Menyu");
            Console.WriteLine("1. Masın Elave et");
            Console.WriteLine("2. Masınlara Bax");
            Console.WriteLine("3. Masın İcareye Ver");
            Console.WriteLine("0. Geri");
            Console.Write("Secim: ");
            string ch = Console.ReadLine();

            switch (ch)
            {
                case "1": rentSystem.AddCar(); break;
                case "2": rentSystem.ShowCars(); break;
                case "3": rentSystem.RentCar(); break;
                case "0": return;
                default: Console.WriteLine("Yanlıs secim!"); break;
            }
        }
    }

    static void BankMenu(Bank bank)
    {
        while (true)
        {
            Console.WriteLine(" Bank Menyu");
            Console.WriteLine("1. Bank Accountum");
            Console.WriteLine("2. Emeliyyatlarım");
            Console.WriteLine("0. Geri");
            Console.Write("Secim: ");
            string ch = Console.ReadLine();

            switch (ch)
            {
                case "1": bank.ShowAccount(); break;
                case "2": bank.ShowTransactions(); break;
                case "0": return;
                default: Console.WriteLine("Yanlıs secim"); 
                    break;
            }
        }
    }
}

