using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormMovimientos.clases
{
    public class Product
    {
        public string Codigo { get; set; }
        public string Nombre { get; set; }
        public string Categoria { get; set; }
        public decimal Precio { get; set; }
        public int Stock { get; set; }

        public Product()
        {
            Codigo = "";
            Nombre = "";
            Categoria = "";
            Precio = 0;
            Stock = 0;
        }
    }
}