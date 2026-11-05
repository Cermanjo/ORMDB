using System;
using System.Collections.Generic;
using System.Text;

namespace ORMDB.Models
{
    public class Car
    {
        public int ID {  get; set; } // PK pro tuto db
        public string Brand { get; set; }
        public string CarModel { get; set; }

        public override string ToString()
        {
            return $"ID: {ID} Brand: {Brand} Carmodel {CarModel}";
        }
    }
}
