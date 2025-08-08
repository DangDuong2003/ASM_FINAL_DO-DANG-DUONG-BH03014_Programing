using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ámdba
{
    internal class Cl
    {
        String Fullname;
        String Numbers;
        String CustomerType;
        double Numberoflastmonth;
        double Numberofthismonth;
        double Numberofmoney;


        public Cl(string fullname, string numbers, string customerType, double numberoflastmonth, double numberofthismonth)
        {
            Fullname = fullname;
            Numbers = numbers;
            CustomerType = customerType;
            if (numberofthismonth > numberoflastmonth)
            {
                Numberoflastmonth = numberoflastmonth;
                Numberofthismonth = numberofthismonth;
                Numberofmoney = Money(numberoflastmonth, numberofthismonth, customerType);
            }
            else
            {
                throw new Exception("this < last");
            }
                Numberoflastmonth = numberoflastmonth;
            Numberofthismonth = numberofthismonth;
            
        }


        private double Money( double numberoflastmonth, double numberofthismonth, string customerType)
        {
            double water = numberofthismonth - numberoflastmonth;
            switch(customerType)
            {
                case "Household customer":
                    return water * 5.973;
                case "Administrative agency, public services":
                    return water * 9.955;
                case "Production units":
                    return water * 11.615;
                case "Business services":
                    return water * 22.068;
                default:
                    return 0;
            }
            
        }
        public double getmoney()
        {
            return this.Numberofmoney;
        }
        public string getnumber()
        {
            return this.Numbers.ToString();
        }
        public string getfullname()
        {
            return this.Fullname;
        }
        public double getnumberoflastmonth()
        {
            return this.Numberoflastmonth;
        }
        public double getnumberofthismonth()
        {
            return this.Numberofthismonth;
        }
        public string getcustomertype()
            { return this.CustomerType; }
    }
}
