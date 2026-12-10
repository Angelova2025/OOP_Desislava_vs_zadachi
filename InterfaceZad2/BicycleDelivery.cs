using System;
using System.Collections.Generic;
using System.Text;

namespace zad2
{
    internal class BicycleDelivery : IDelivery
    {
        public void Delivery(string adress)
        {
            Console.WriteLine($"Доставка с велосипед до {adress} ");
        }
    }
}
