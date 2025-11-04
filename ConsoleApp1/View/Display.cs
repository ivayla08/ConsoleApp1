using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.View
{
    public class Display
    {
        public Display()
        {
            Credit = 0;
            Percent = 0;
            MonthsSrok = 0;
            Money = "";
            GetValue();
        }

        public double Credit { get; set; }
        public double Percent { get; set; }
        public double MonthsSrok { get; set; }
        public string Money { get; set; }

        public void GetValue()
        {
            Console.WriteLine("vuvedi credit");
            Credit=double.Parse(Console.ReadLine());
            Console.WriteLine("vuvedi procent");
            Percent = double.Parse(Console.ReadLine());
            Console.WriteLine("vuvedi srok");
            MonthsSrok = double.Parse(Console.ReadLine());
        }

        public void Show()
        {
            Console.WriteLine(Money);
        }
    }
}
