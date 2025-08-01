using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RealtimeExaAbstract
{
    abstract class Customer
    {
        internal void AboutInfo()
        {
            Console.WriteLine("Electricity department information");    
        }
        internal abstract void CalculateBill(int totalunits);
    }
    class IndustryCustomer:Customer
    {
        internal override void CalculateBill(int totalunits)
        {
            int bill = totalunits * 8;
            Console.WriteLine("Industry customer bill is: " + bill);
        }
    }
    class DomesticCustomer:Customer
    {
        internal override void CalculateBill(int totalunits)
        {
            int bill = totalunits * 4;
            Console.WriteLine("Domestic customer bill is: " + bill);
        }
    }
    class CommercialCustomer : Customer
    {
        internal override void CalculateBill(int totalunits)
        {
            int bill = totalunits * 6;
            Console.WriteLine("Commercial customer bill is: " + bill);
        }
    }
    class AgriculturalCustomer : Customer
    {
        internal override void CalculateBill(int totalunits)
        {
            int bill = totalunits * 0;
            Console.WriteLine("Agricultural customer bill is: " + bill);
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Customer cust=new IndustryCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
            cust = new DomesticCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
            cust = new CommercialCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
            cust = new AgriculturalCustomer();
            cust.AboutInfo();
            cust.CalculateBill(100);
        }
    }
}
