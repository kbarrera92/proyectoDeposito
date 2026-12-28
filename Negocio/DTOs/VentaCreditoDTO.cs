using System;

namespace Negocio.DTOs
{
    public class VentaCreditoDTO
    {
        public int IdVenta { get; set; }
        public DateTime? Fecha { get; set; }
        public string Concepto { get; set; }
        public decimal Total { get; set; }
        public decimal Abonado { get; set; }
        public DateTime? FechaCobro { get; set; }
        public bool Cobrada { get; set; }

        public decimal Saldo
        {
            get { return Cobrada ? 0m : Total - Abonado; }
        }

        public string Estado
        {
            get { return Cobrada ? "Cobrada" : "Pendiente"; }
        }

        public int? DiasPendiente
        {
            get
            {
                if (Cobrada || !Fecha.HasValue) return null;
                return (DateTime.Today - Fecha.Value.Date).Days;
            }
        }
    }

    public class AbonoVentaCreditoDTO
    {
        public int Id { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Importe { get; set; }
        public string Usuario { get; set; }
    }
}
