using o11;
internal class Program
{
    private static void Main(string[] args)
    {
        Dictionary<Guid, Car> garage = new Dictionary<Guid, Car>();
        garage[Guid.NewGuid()] = new Car("Mustang");
        garage[Guid.NewGuid()] = new Car("Superbird");

        foreach (var item in garage)
        {
            Console.WriteLine($"ID:{item.Value.Id} | Model:{item.Value.Model}");
        }
    }
}