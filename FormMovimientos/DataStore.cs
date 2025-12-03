using System;
using System.Collections.Generic;



namespace FormMovimientos.clases
{
    public static class DataStore
    {
        public static List<Product> Productos { get; set; }

        static DataStore()
        {
            Productos = new List<Product>();
        }
    }
}