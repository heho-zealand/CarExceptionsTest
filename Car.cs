using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExceptionsTest
{
    class Car
    {
        private string _brand;
        private string _model;
        private string _regNo;
        private int _horsePower;
        private int _doors;

        public string Brand
        {
            get { return _brand; }
            set
            {
                if (String.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Brand må ikke være null, emty eller kun bestå af blanktegn");
                _brand = value;
            }
        }

        public string Model
        {
            get { return _model; }
            set
            {
                if (value == null) throw new ArgumentNullException("Model må ikke være null");
                if (value.Equals("")) throw new ArgumentException("Model skal have en værdi");
                if (value.Length > 20) throw new ArgumentException("Model må max indeholde 20 karakterer");
                _model = value;
            } 
        }

        public string RegNo
        {
            get { return _regNo; }
            set
            {
                if (value == null) throw new ArgumentNullException("RegNo må ikke være null");
                if (value.Equals("")) throw new ArgumentException("RegNo skal have en værdi");
                char[] temp = value.ToCharArray();
                string tal = value.Substring(2, 5);

                if (!char.IsLetter(temp[0]) || !char.IsLetter(temp[1]) || !int.TryParse(tal, out int i)) throw new ArgumentException("RegNo skal have formattet: 2 bogstaver og 5 tal");
                _regNo = value;
            }
        } 

        public int HorsePower { get; set; }
       
        public int Doors { get; set; }
       
        public Car()
        {
            
        }

        public Car(string brand, string model, string regNo, int horsePower, int doors)
        {
            Brand = brand;
            Model = model;
            RegNo = regNo;
            HorsePower = horsePower;
            Doors = doors;
        }

        protected bool Equals(Car other)
        {
            return Brand == other.Brand && Model == other.Model && RegNo == other.RegNo && HorsePower == other.HorsePower && Doors == other.Doors;
        }

        public override bool Equals(object obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Car) obj);
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Brand, Model, RegNo, HorsePower, Doors);
        }

        public override string ToString()
        {
            return $"Brand: {Brand}, Model: {Model}, RegNo: {RegNo}, HorsePower: {HorsePower}, Doors: {Doors}";
        }
    }
}
