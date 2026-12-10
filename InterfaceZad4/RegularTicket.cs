using System;
using System.Collections.Generic;
using System.Text;

namespace zad4
{
    internal class RegularTicket: ITicket
    {
        public int CalculatePrice(int count)
        {
            return count * 12;
        }
    }
}
