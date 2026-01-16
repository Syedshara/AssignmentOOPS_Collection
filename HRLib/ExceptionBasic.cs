using System;
using System.Collections.Generic;
using System.Text;

namespace HRLib
{
    public class ExceptionBasicPay : Exception
    {
        public ExceptionBasicPay() { }

        public ExceptionBasicPay(string message) : base(message) { }
    }
}
