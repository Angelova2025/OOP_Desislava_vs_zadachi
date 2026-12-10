namespace zad2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IDelivery bicyle = new BicycleDelivery();
            IDelivery car = new CarDelivery();

            bicyle.Delivery("ул. Роза 5");
            car.Delivery("ул. Липа 12");

        }
    }
}
