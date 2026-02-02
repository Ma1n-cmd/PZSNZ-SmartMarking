using System;
using System.Collections.Generic;
using System.Text;

namespace Smart_Marking.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int ShelfLifeHours { get; set; }
        public string Category { get; set; }
    }
}
