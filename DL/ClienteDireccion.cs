using System;
using System.Collections.Generic;

namespace DL
{
    public partial class ClienteDireccion
    {
        public int IdClienteDireccion { get; set; }
        public int IdCliente { get; set; }
        public int IdDireccion { get; set; }
        public string Tipo { get; set; }

        public virtual Clientes IdClienteNavigation { get; set; }
        public virtual Direccion IdDireccionNavigation { get; set; }
    }
}
