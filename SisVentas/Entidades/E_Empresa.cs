
using System;

namespace SisVentas.Entidades
{
    public class E_Empresa
    {
        public int codigo_em { get; set; }
        public string nombre_em { get; set; }
        public string nrodocumento_em { get; set; }
        public string direccion_em { get; set; }
        public string telefono_em { get; set; }
        public string correo_em { get; set; }
        public byte[] logo_em { get; set; }
    }
}
