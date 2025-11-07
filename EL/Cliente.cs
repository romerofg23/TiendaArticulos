using System;
using System.Collections.Generic;
using System.Text;

namespace EL
{
    public class Cliente
    {
        public int IdCliente { get; set; }
        public string Nombre { get; set; }
        public string Apellidos { get; set; }

        public List<Articulo> Carrito { get; set; }
    }
}
