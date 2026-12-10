using System;
using System.Collections.Generic;
using System.Text;

namespace zad2
{
    internal class CarDelivery : IDelivery
    {
        public void Delivery(string adress)
        {
            Console.WriteLine($"Доставка с автомобил до {adress} ");
        }


    }
}
