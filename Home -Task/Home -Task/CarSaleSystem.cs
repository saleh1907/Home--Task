namespace Home__Task;

public  class CarSaleSystem
{
    private List<Car> cars = new List<Car>();
    private Bank bank;

    public CarSaleSystem(Bank bank)
    {
        this.bank = bank;
    }

    public void AddCar()
    {
        Console.Write("Marka: ");
        string brand = Console.ReadLine();
        Console.Write("Model: ");
        string model = Console.ReadLine();
        Console.Write("İl: ");
        int year = int.Parse(Console.ReadLine());
        Console.Write("Alıs qiymeti: ");
        double cost = double.Parse(Console.ReadLine());
        Console.Write("Satıs qiymeti: ");
        double sale = double.Parse(Console.ReadLine());
        Console.Write("İcare qiymeti: ");
        double rent = double.Parse(Console.ReadLine());

        if (bank.Pay(cost, "Yeni masın alısı"))
        {
            Car car = new Car(cars.Count + 1, brand, model, year, cost, sale, rent);
            cars.Add(car);
            Console.WriteLine(" Masın uqurla elave olundu!");
        }
    }

    public void ShowCars()
    {
        if (cars.Count == 0)
        {
            Console.WriteLine(" Masın yoxdur");
            return;
        }

        foreach (var c in cars)
            Console.WriteLine(c);
    }

    public void DeleteCar()
    {
        ShowCars();
        Console.Write("Silinecek masının ID-si: ");
        int id = int.Parse(Console.ReadLine());
        var car = cars.FirstOrDefault(x => x.Id == id);
        if (car != null)
        {
            cars.Remove(car);
            Console.WriteLine(" Masın silindi!");
        }
        else
            Console.WriteLine(" Bele masın tapılmadı!");
    }

    public void SellCar()
    {
        ShowCars();
        Console.Write("Satılacaq masının ID-si: ");
        int id = int.Parse(Console.ReadLine());
        var car = cars.FirstOrDefault(x => x.Id == id);
        if (car != null)
        {
            bank.Receive(car.SalePrice, $"{car.Brand} {car.Model} satıldı");
            cars.Remove(car);
            Console.WriteLine($" {car.Brand} {car.Model} satıldı!");
        }
        else
            Console.WriteLine(" Bele masın tapılmadı!");
    }

    public List<Car> GetCars() => cars;
}
