namespace zad_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IAnimal animal = new Dog();
            animal.MakeSound();

            animal = new Cat();
            animal.MakeSound();
        }
    }
}
