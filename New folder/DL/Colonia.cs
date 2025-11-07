using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Colonia
    {
        public Colonia()
        {
            Direccion = new HashSet<Direccion>();
        }

        public int IdColonia { get; set; }
        public string Nombre { get; set; }
        public string CodigoPostal { get; set; }
        public int IdMunicipio { get; set; }

        public virtual Municipio IdMunicipioNavigation { get; set; }
        public virtual ICollection<Direccion> Direccion { get; set; }
    }
}
