namespace zad2
{
    class Ticket
    {
        public string ShowName;
        public decimal Price;
        public Ticket(string showName, decimal price)
        {
            ShowName = showName;
            Price = price;
        }
        public void PrintTicket()
        {
            Console.WriteLine("Projekciq: " + ShowName);
            Console.WriteLine("Cena: " + Price.ToString("F2"));
        }
    }
    class StudentTicket : Ticket 
    {
        public string SchoolName;
        public StudentTicket(string showName, decimal price, string schoolName) : base(showName, price)
        {
            SchoolName = schoolName;
        }
        public void PrintStudentTicket()
        {
            PrintTicket();
            Console.WriteLine($"Uchilishte: {SchoolName}");
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            StudentTicket ticket = new StudentTicket(
                "Kosmichesko prikliuchenie",
                5.50m,
                "Su Jordan Jovkov"

                );
            ticket.PrintStudentTicket();
                }
    }
}
