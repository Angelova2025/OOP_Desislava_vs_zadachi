using System;

namespace zad3
{
    class Character
    {
        public string Name;
        public Character(string name)
        {
            Name = name;

        }
        public virtual void Speek()
        {
            Console.WriteLine(Name + $":Gotov sum za prikliuchenie!");
        }
    }
    class Dragon : Character { 
    public Dragon(string name) : base(name)
        {

        }
        public override void Speek()
        {
            Console.WriteLine(Name + ":Pazete si shapkite, shte bulvam ogun!");
        }

    }
    class Wizard : Character
    {
        public Wizard(string name) : base(name)
        {

        }
        public override void Speek()
        {
            Console.WriteLine(Name + ":Lunen luch, pokaji ni putq!");
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
        Character hero = new Character("Leo");
            Dragon drakula = new Dragon("Iskro");
            Wizard wizo = new Wizard("Mira");
            
            hero.Speek();
            drakula.Speek();
            wizo.Speek();

        }
    }
}
