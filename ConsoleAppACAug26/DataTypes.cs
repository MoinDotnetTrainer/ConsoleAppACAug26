using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleAppACAug26
{
    internal class DataTypes
    {
        public void DTExample()
        {
            // DataTypes in C#:

            // Interger
            // String 
            //floting
            // other

            // 0-9
            // byte short int long
            // 1 2 4 8 
            // 0-255
            // Byte --> byte sbyte
            byte b = 255; // + value // unsigned
            sbyte sb = 23; // +-  // signed

            // floating
            // float double decimal 
            float f = 34.54f;
            double d = 34.45;
            decimal dm = 345.45m;

            //string 
            string Uname = "Hello World";

            char c = 'A'; // single character 

            bool status = true;


            // other categories
            // var dynamic & object

            // Compile
            var v1 = 234;
            v1 = 3;
            v1 = 56;

            var v2 = 435.45;
            var v3 = "Hello World";
            var v4 = true;


            // runtime, value
            dynamic d1 = 234;
            d1 = 34.54;
            dynamic d2 = 34.45;
            dynamic d3 = "Hello World";
            dynamic d4 = true;
            dynamic d5 = 35;
            dynamic res1 = d1 + d5;


            // reference type
            object o1 = 34;
            o1 = 234.34;
            object o2 = 34.45;
            object o3 = "Hello World";
            object o4 = true;
            object o5 = 34;
            object res = (int)o1 + (int)o5;

            // value type vs reference type 
            // len is fixed --> value 
            // int byte float double decimal bool char  
            // stack

            // len is not fixed --> reference   
            // string object arrays
            // Heap

            // nullable types
            int? i = null;
            byte? b1 = null;
            Nullable<int> i1 = null;

            // ref acn hold null value dirtly
            string str = null;

            // arrays 
            int[] x2 = { 34, 35, 46 };

            int?[] x3 = { 23, null };

            var x5 = 67;



        }

        public void ReadLine()
        {
            Console.WriteLine("Enter Uname");
            string uName = Console.ReadLine();// scanf
            Console.WriteLine("Uname is :" + uName);
            Console.WriteLine($"Uanme is {uName}");


            Console.WriteLine("Enter ur AGe");
            int age = Convert.ToInt32(Console.ReadLine());
            int age1 = int.Parse(Console.ReadLine());
            // 12 , 23.45 , true --> string "12" , "23.45" , "true"
            // convertion or pasring
            Console.WriteLine("Age is :" + age);
            Console.WriteLine("Age is :" + age1);
        }

        public void ConvertExample()
        {
            string str = null;
            // int x = Convert.ToInt32(str); // 0
            int y = int.Parse(str); //  error
                                    //  Console.WriteLine(x);
            Console.WriteLine(y);
        }

        public void Boxing()
        {
            // value type to reference type --> boxing

            int x = 34;
            object str = x.ToString(); // boxing
            int y = (int)str; // unboxing
        }

        public void Implict()
        {
            // lower to higher --> implicit , auto 

            byte b = 34;
            int x = b;

            int y = 234343;
            byte b1 = (byte)y; // explicit    , manually
            // loss of data // 
        }
    }
}
