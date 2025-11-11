using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PHONE
{
    static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ایجاد دو شیء از کلاس Phone
            PHONE phone1 = new PHONE( );
            PHONE phone2 = new PHONE("Samsung", "Galaxy S24", 256, 35000);
           
            //Console.WriteLine("phone1: " + phone1.brand + "-" + phone1.model + "-" + phone1.storage + "-" + phone1.price);
            //عنوان و مقدار خالی
            Console.WriteLine(phone1.showPhone());
            // مقداردهی به شیء اول
            phone1.brand = "Apple";
            phone1.model = "iPhone 15";
            phone1.storage = 512;
            phone1.price = 60000;

            Console.WriteLine(phone1.showPhone());
            Console.WriteLine(phone2.showPhone());
            // اجرای متدها
            phone1.call();
            phone2.hangUp();

            // انتساب شیء دوم به اول (کپی شدن مقدار)
            phone2 = phone1;

            Console.WriteLine("After:");
            Console.WriteLine("phone2: " + phone2.showPhone());

        }
    }
}
