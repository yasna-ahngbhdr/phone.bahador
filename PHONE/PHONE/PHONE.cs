using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PHONE
{
    class PHONE
    {
        // Fields (فیلدها)
        private string _brand;
        private string _model;
        private int _storage;
        private int _price;

        // Constructors (سازنده‌ها)
        public PHONE()
        {
           _brand = "";
           _model = "";
           _storage = 0;
           _price = 0;
        }

        public PHONE(string b, string m, int s, int p)
        {
            _brand = b;
            _model = m;
            _storage = s;
            _price = p;
        }

        // Properties (ویژگی‌ها)
        public string brand
        {
            get { return _brand; }
            set { _brand = value; }
        }

        public string model
        {
            get { return _model; }
            set { _model = value; }
        }

        public int storage
        {
            get { return _storage; }
            set { if (value > 0) _storage = value; }
        }

        public int price
        {
            get { return _price; }
            set { if (value > 0) _price = value; }
        }

        // Methods (متدها)
        public void call()
        {
            Console.WriteLine("The phone is making a call...");
        }

        public void hangUp()
        {
            Console.WriteLine("The phone call ended.");
        }

        public string showPhone()
        {
            string result = "Brand: " + _brand + " | Model: " + _model + " | Storage: " + _storage + "GB | Price: $" + _price;
            return result;
        }
    }
}
