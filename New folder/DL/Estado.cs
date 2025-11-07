using System;
using System.Collections.Generic;

namespace DL
{
    public partial class Estado
    {
        public Estado()
        {
            Municipio = new HashSet<Municipio>();
        }

        public int IdEstado { get; set; }
        public string Nombre { get; set; }

        public virtual ICollection<Municipio> Municipio { get; set; }
    }
}
