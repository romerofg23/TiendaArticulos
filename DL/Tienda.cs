using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Tienda
    {
        public Tienda()
        {
            ArticuloTienda = new HashSet<ArticuloTienda>();
            TiendaDireccion = new HashSet<TiendaDireccion>();
        }

        public int IdTienda { get; set; }
        public string Sucursal { get; set; }

        public virtual ICollection<ArticuloTienda> ArticuloTienda { get; set; }
        public virtual ICollection<TiendaDireccion> TiendaDireccion { get; set; }
    }
}
