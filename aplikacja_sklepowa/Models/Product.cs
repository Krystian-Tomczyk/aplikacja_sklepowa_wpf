using System;
using System.Collections.Generic;
using System.Text;

namespace aplikacja_sklepowa.Models
{
    public class Product
    {
        public string barcode { get; set; }
        public string name { get; set; }
        public string description { get; set; }
        public decimal price { get; set; }
        public int stockQuantity { get; set; }
    }
}
