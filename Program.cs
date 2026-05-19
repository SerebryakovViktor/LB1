using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace серебряков_Виктор
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Student st = new Student();
            st.FullName = "Иванов";
            st.estimation1 = 3;
            st.estimation2 = 5;
            st.Show();

            Console.WriteLine($"Средняя оценка = {st.SredOcenka()}");
            Console.ReadKey();
        }
        class Student
        {
            public string FullName;
            public double estimation1;
            public double estimation2;
            public void Show()
            {
                Console.WriteLine($"FullName = {FullName}, estimation1 = {estimation1}  estimation2 = {estimation2}");
            }
            public double SredOcenka()
            {
                return (estimation1 + estimation2) / 2;
            }


        }
    }
}
        

