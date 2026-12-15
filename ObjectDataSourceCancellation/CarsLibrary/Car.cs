namespace ObjectDataSourceCancellation.CarsLibrary;

public sealed class Car
{
    public Car(string manufacturer, string model, int year)
    {
        this.Manufacturer = manufacturer;
        this.Model = model;
        this.Year = year;
    }

    public string Manufacturer { get; }
    public string Model { get; }
    public int Year { get; }
}
