using FormMovimientos.clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FormMovimientos.clases
{
    public class ProductosRepo
    {
        public static List<Producto> ObtenerProductos()
        {
            return DataStore.Productos;
        }
    }
}