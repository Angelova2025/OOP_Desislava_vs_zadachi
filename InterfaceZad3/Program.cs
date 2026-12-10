namespace zad3
{
    internal class Program
    {
        static void Main(string[] args)
        {
IReward coin = new Coin();
            IReward crystal = new Crystal();
            int total = 2 * coin.GetPoints() + crystal.GetPoints();
            Console.WriteLine($"Общо точки: {total}");       
        }
    }
}
