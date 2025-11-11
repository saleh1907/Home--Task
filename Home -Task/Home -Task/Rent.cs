namespace Home__Task;

public class RentSystem
{
    private List<Car> rentCars = new List<Car>();
    private Bank bank;

    public RentSystem(Bank bank)
    {
        this.bank = bank;
    }

    public void AddCar()
    {
        Console.Write("Markani daxil edin: ");
        string brand = Console.ReadLine();
        Console.Write("Modeli daxil edin ");
        string model = Console.ReadLine();
        Console.Write("İli daxil edin ");
        int year = int.Parse(Console.ReadLine());
        Console.Write("İcare qiymetini daxil edin ");
        double rent = double.Parse(Console.ReadLine());

        Car car = new Car(rentCars.Count + 1, brand, model, year, 0, 0, rent);
        rentCars.Add(car);
        Console.WriteLine(" Masın icare sistemine elave olundu!");
    }

    public void ShowCars()
    {
        if (rentCars.Count == 0)
        {
            Console.WriteLine(" İcareye masın yoxdur");
            return;
        }

        foreach (var c in rentCars)
            Console.WriteLine(c);
    }

    public void RentCar()
    {
        ShowCars();
        Console.Write("İcareye veriləcək masının ID-si: ");
        int id = int.Parse(Console.ReadLine());
        var car = rentCars.FirstOrDefault(c => c.Id == id);
        if (car == null)
        {
            Console.WriteLine(" vBele masın tapılmadı!");
            return;
        }

        if (car.IsRented)
        {
            Console.WriteLine(" Bu masın artıq icarededir");
            return;
        }

        car.IsRented = true;
        bank.Receive(car.RentPrice, $"{car.Brand} {car.Model} icareye verildi");
        Console.WriteLine($" {car.Brand} {car.Model} icareye verildi!");
    }
}
