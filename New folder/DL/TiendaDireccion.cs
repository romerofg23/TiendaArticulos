using System;
using System.Collections.Generic;

namespace DL
{
    public partial class TiendaDireccion
    {
        public int IdTiendaDireccion { get; set; }
        public int IdTienda { get; set; }
        public int IdDireccion { get; set; }

        public virtual Direccion IdDireccionNavigation { get; set; }
        public virtual Tienda IdTiendaNavigation { get; set; }
    }
}
