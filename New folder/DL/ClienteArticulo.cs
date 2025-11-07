using System;
using System.Collections.Generic;

namespace DL
{
    public partial class ClienteArticulo
    {
        public int IdClienteArticulo { get; set; }
        public int IdCliente { get; set; }
        public int IdArticulo { get; set; }
        public DateTime Fecha { get; set; }

        public virtual Articulos IdArticuloNavigation { get; set; }
        public virtual Clientes IdClienteNavigation { get; set; }
    }
}
