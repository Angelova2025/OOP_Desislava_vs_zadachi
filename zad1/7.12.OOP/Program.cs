using System;
namespace _7._12.OOP
{
    class Robot
    {
        public string Name;
        public Robot (string name)
        {
            Name = name;
        }
        public void Inroduce()
        {
            Console.WriteLine($"Az sum robot: " + Name);
        }

    }
    class LibrarianRobot : Robot
    {
        public LibrarianRobot(string name) : base(name)
        {
        }

        public void Findbook(string title)
        {
            Console.WriteLine($"Namerix knigata {title}");
        }
    }
    class DeliveryRobot : Robot
    {
        public DeliveryRobot(string name) : base(name)
        {

        }
        public void DeliveryTo(int room)
        {
            Console.WriteLine($"Robota e v staq {room}");
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
          LibrarianRobot robot1 = new LibrarianRobot("Bukvi");
          DeliveryRobot robot2 = new DeliveryRobot("Romi");

            robot1.Inroduce();
            robot1.Findbook("Malkiqt princ");

        robot2.Inroduce();
            robot2.DeliveryTo(204);

        }
    }
}
