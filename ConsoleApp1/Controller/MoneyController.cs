using ConsoleApp1.Model;
using ConsoleApp1.View;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Controller
{
    public class MoneyController
    {
        Display display;
        Vnoski vnoski;

        public MoneyController()
        {
            display=new Display();
            vnoski = new Vnoski(display.Credit, display.Percent, display.MonthsSrok);
            display.Money = vnoski.Money();
            display.Show();
        }
    }
}
