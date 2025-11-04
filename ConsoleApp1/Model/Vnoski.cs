using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1.Model
{
    public class Vnoski
    {
        private double credit;
        private double percent;
        private double monthsSrok;
        public Vnoski(double credit, double percent, double monthsSrok)
        {
            Credit = credit;
            Percent = percent;
            MonthsSrok = monthsSrok;
        }

        public double Credit 
        {
            get { return credit; }
            set
            {
                if (value < 0) throw new ArgumentException("Invalid credit");
                credit = value;
            }
        }
        public double Percent
        {
            get { return percent; }
            set
            {
                if (value >100 ) throw new ArgumentException("Invalid percent");
                percent = value;
            }
        }
        public double MonthsSrok
        {
            get { return monthsSrok; }
            set
            {
                if (value < 0) throw new ArgumentException("Invalid srok");
                monthsSrok = value;
            }
        }

        public string Money()
        {
            double r = Percent / 100 / 12;
            double monthlyVnoska= Credit*r* Math.Pow((1 + r),MonthsSrok)/(Math.Pow(1+r,MonthsSrok)-1);            
            double total = MonthsSrok * monthlyVnoska;         
            
            return $"Mesechna vnoska {monthlyVnoska:f2} lv \nObshto {total:f2} lv \n{total-Credit:f2}lv";
        }

       
    }
}
