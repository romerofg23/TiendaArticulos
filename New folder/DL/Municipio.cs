using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Municipio
    {
        public Municipio()
        {
            Colonia = new HashSet<Colonia>();
        }

        public int IdMunicipio { get; set; }
        public string Nombre { get; set; }
        public int IdEstado { get; set; }

        public virtual Estado IdEstadoNavigation { get; set; }
        public virtual ICollection<Colonia> Colonia { get; set; }
    }
}
