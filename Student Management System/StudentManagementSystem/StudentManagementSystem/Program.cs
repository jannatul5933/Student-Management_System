using StudentManagementSystem.Factory;
using StudentManagementSystem.SMS_Test;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IFactory repoFactory = new AppFactory();
            Console.WriteLine("**********************************************************************");
            Console.WriteLine("\t\tFactory Pattern");
            Console.WriteLine("**********************************************************************");
            AppTest test = new AppTest(repoFactory);
            test.Run();

            Console.WriteLine("\n**********************************************************************");
            Console.WriteLine("\t\tMethod Pattern");
            Console.WriteLine("**********************************************************************");
            MethodPattern test2 = new MethodPattern();
            test2.Run(repoFactory);
            Console.WriteLine("\n**********************************************************************");
            Console.WriteLine("\t\tEnd");

            Console.ReadKey();
        }
    }
}
