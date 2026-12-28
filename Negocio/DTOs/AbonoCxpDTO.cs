using System;

namespace Negocio.DTOs
{
    public class AbonoCxpDTO
    {
        public int IdAbono { get; set; }
        public DateTime? Fecha { get; set; }
        public int? IdCuenta { get; set; }
        public string Proveedor { get; set; }
        public string DocumentoCompra { get; set; }
        public string NoRecibo { get; set; }
        public decimal Importe { get; set; }
    }
}
