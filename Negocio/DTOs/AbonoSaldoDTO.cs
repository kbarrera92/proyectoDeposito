using System;

namespace Negocio.DTOs
{
    public class AbonoSaldoDTO
    {
        public long IdAbono { get; set; }
        public DateTime? Fecha { get; set; }
        public int? IdCliente { get; set; }
        public string Cliente { get; set; }
        public decimal Importe { get; set; }
    }
}
