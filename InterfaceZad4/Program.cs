namespace zad4
{
    internal class Program
    {
        static void Main(string[] args)
         {
            ITicket student = new StudentTicket();
            ITicket regular = new RegularTicket();

            int studentPrice = student.CalculatePrice(3);
            int regularPrice = regular.CalculatePrice(2);
            int finalPrice = studentPrice + regularPrice;
            Console.WriteLine($"Ученически билети: {studentPrice} евро");
            Console.WriteLine($"Стандартни билети: {regularPrice} евро");
            Console.WriteLine($"Общо за групата: {finalPrice} евро");
        }
    }
}
