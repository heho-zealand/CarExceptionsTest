using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarExceptionsTest
{
    public class CarValidate : IValidate
    {
        public string Brand { get; set; }
        public string Model { get; set; }
        public string RegNo { get; set; }
        public int HorsePower { get; set; }
        public int Doors { get; set; }

        public CarValidate()
        {
        }

        public CarValidate(string brand, string model, string regNo, int horsePower, int doors)
        {
            Brand = brand;
            Model = model;
            RegNo = regNo;
            HorsePower = horsePower;
            Doors = doors;
        }

        public void ValidateBrand()
        {
            if (String.IsNullOrWhiteSpace(Brand))
                throw new ArgumentException("Brand må ikke være null, empty eller kun bestå af blanktegn");
        }

        public void ValidateModel()
        {
            if (Model == null) throw new ArgumentNullException("Model må ikke være null");
            if (Model.Equals("")) throw new ArgumentException("Model skal have en værdi");
            if (Model.Length > 20) throw new ArgumentException("Model må max indeholde 20 karakterer");
        }

        public void ValidateRegNo()
        {
            if (RegNo == null) throw new ArgumentNullException("RegNo må ikke være null");
            if (RegNo.Equals("")) throw new ArgumentException("RegNo skal have en værdi");
            char[] temp = RegNo.ToCharArray();
            string tal = RegNo.Substring(2, 5);

            if (!char.IsLetter(temp[0]) || !char.IsLetter(temp[1]) || !int.TryParse(tal, out int i)) throw new ArgumentException("RegNo skal have formattet: 2 bogstaver og 5 tal");
        }

        public void Validate()
        {
            ValidateBrand();
            ValidateModel();
            ValidateRegNo();
        }

        public override bool Equals(object obj)
        {
            return obj is CarValidate validate &&
                   Brand == validate.Brand &&
                   Model == validate.Model &&
                   RegNo == validate.RegNo &&
                   HorsePower == validate.HorsePower &&
                   Doors == validate.Doors;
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
