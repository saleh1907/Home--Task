namespace Home__Task;

public class Car
{
    public int Id { get; set; }
    public string Brand { get; set; }
    public string Model { get; set; }
    public int Year { get; set; }
    public double CostPrice { get; set; }
    public double SalePrice { get; set; }
    public double RentPrice { get; set; }
    public bool IsRented { get; set; } = false;

    public Car(int id, string brand, string model, int year, double cost, double sale, double rent)
    {
        Id = id;
        Brand = brand;
        Model = model;
        Year = year;
        CostPrice = cost;
        SalePrice = sale;
        RentPrice = rent;
    }

    public override string ToString()
    {
        return $"{Id}. {Brand} {Model} ({Year}) - Alıs: {CostPrice} AZN | Satıs: {SalePrice} AZN | İcare: {RentPrice} AZN | Status: {(IsRented ? "İcarede" : "Azad")}";
    }
}
