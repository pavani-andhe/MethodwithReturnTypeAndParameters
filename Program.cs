using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MethodwithReturnTypeAndParameters
{
    public class MyClass
    {
        public int Add(int x,int y)
        {

            return x + y;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            MyClass obj = new MyClass();
            int res=obj.Add(10,20);
            Console.WriteLine(res);
        }
    }
}
