using System;
using System.Collections.Generic;
using System.Text;

namespace zad4
{
    internal class StudentTicket :ITicket
    {
        public int CalculatePrice(int count)
        {
            return count * 8;
        }
    }
}
