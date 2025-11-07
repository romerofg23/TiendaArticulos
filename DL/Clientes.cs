using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Clientes
    {
        public Clientes()
        {
            ClienteArticulo = new HashSet<ClienteArticulo>();
            ClienteDireccion = new HashSet<ClienteDireccion>();
        }

        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        public virtual ICollection<ClienteArticulo> ClienteArticulo { get; set; }
        public virtual ICollection<ClienteDireccion> ClienteDireccion { get; set; }
    }
}
