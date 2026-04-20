using CarDealership.Library;

namespace CarDealership.Console
{
    class Program
    {
        static void Main(string[] args)
        {
            System.Console.WriteLine("=== Автосалон 'АвтоМир' ===\n");

            double price = CarPriceCalculator.CalculatePrice(1500000, 0, ClientType.VIP, true);
            System.Console.WriteLine($"VIP клиент, новый авто: {price} руб.");

            System.Console.WriteLine("\nНажмите любую клавишу...");
            System.Console.ReadKey();
        }
    }
}