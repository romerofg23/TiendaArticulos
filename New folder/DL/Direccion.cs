using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Direccion
    {
        public Direccion()
        {
            ClienteDireccion = new HashSet<ClienteDireccion>();
            TiendaDireccion = new HashSet<TiendaDireccion>();
        }

        public int IdDireccion { get; set; }
        public string Calle { get; set; }
        public string NumeroExterior { get; set; }
        public int IdColonia { get; set; }

        public virtual Colonia IdColoniaNavigation { get; set; }
        public virtual ICollection<ClienteDireccion> ClienteDireccion { get; set; }
        public virtual ICollection<TiendaDireccion> TiendaDireccion { get; set; }
    }
}
