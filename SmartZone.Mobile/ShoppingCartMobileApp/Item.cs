using System;
using System.Collections.Generic;
using System.Text;

namespace ShoppingCartMobileApp
{
    public class Item
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public double Price { get; set; }
        public string ImageUrl { get; set; }
        public int quant { get; set; }
        public string info { get; set; }
    }
}
