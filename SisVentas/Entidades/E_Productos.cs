
using System;

namespace SisVentas.Entidades
{
    public class E_Productos
    {
        public int codigo_pr { get; set; }
        public string descripcion_pr { get; set; }
        public string codigomanual_pr { get; set; }
        public int? codigo_me { get; set; }
        public int? codigo_fa { get; set; }
        public decimal? pu_costo { get; set; }
        public decimal? pu_venta { get; set; }
        public decimal? pu_descuento { get; set; }
        public int? codigo_us { get; set; }
    }
}
