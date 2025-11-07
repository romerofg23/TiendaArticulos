using System;
using System.Collections.Generic;

namespace DL
{
    public partial class ArticuloTienda
    {
        public int IdArticuloTienda { get; set; }
        public int IdArticulo { get; set; }
        public int IdTienda { get; set; }
        public DateTime Fecha { get; set; }

        public virtual Articulos IdArticuloNavigation { get; set; }
        public virtual Tienda IdTiendaNavigation { get; set; }
    }
}
