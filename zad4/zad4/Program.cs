using System.Collections.Generic;
namespace zad4
{
    abstract class Rover
    {
        public string Name;
        public int Energy;

        public Rover(string name, int energy)
        {
            Name = name;
            Energy = energy;
        }
        public abstract int GetEnergyCost(int distance);
        public  void Travel(int distance)
        {

            int cost = GetEnergyCost(distance);
            if (Energy >= cost) {
            Energy = Energy - cost;
                Console.WriteLine(Name + " достигна модула. Оставяща енергия: " + Energy );
            }
            else
            {
                int missing = cost - Energy;
                Console.WriteLine(Name + " остава на място. Не достигат:  " + missing + " единици енергия.");
            }
        }

    }
    class CargoRover : Rover {
        public int CargoKg;
        public CargoRover(string name, int energy, int cargoKg) : base(name, energy)
        {
            CargoKg = cargoKg;
        }
        public override int GetEnergyCost(int distance) {
        return 2 * distance + CargoKg;
        }
    }
    class ScoutRover : Rover
    {
        public bool CameraOn;
    public ScoutRover(string name, int energy, bool cameraOn) : base(name, energy)
        {
            CameraOn = cameraOn;

        }
        public override int GetEnergyCost(int distance)
        {
            int cost = distance;
            if (CameraOn == true)
            {
                cost = cost + 5;
            }
            return cost;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            List  <Rover> rovers = new List<Rover>();
            rovers.Add(new CargoRover("Атлас", 40, 12));
            rovers.Add(new ScoutRover("Искра", 15, true));
            rovers.Add(new CargoRover("Болт", 18, 3));
            foreach (Rover rover in rovers) {
                rover.Travel(10);
            
            }
        }
    }
}
