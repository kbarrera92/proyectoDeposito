using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using Entidad;

namespace Negocio
{
    /// <summary>
    /// Cotizaciones: documentos informativos. Nunca modifican stock, saldo de clientes ni efectivo.
    /// </summary>
    public class Bs_Cotizacion
    {
        /// <summary>Registra la cotizacion con sus detalles en una transaccion. Devuelve el ID. Lanza excepcion si falla.</summary>
        public static long registrarCotizacion(COTIZACION cotizacion, List<COTIZACIONDETA> detalles)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            using (var tx = db.Database.BeginTransaction())
            {
                db.COTIZACION.Add(cotizacion);
                db.SaveChanges();

                int numero = 1;
                foreach (COTIZACIONDETA detalle in detalles)
                {
                    detalle.ID = numero++;
                    detalle.IDCOTIZACION = cotizacion.ID;
                    db.COTIZACIONDETA.Add(detalle);
                }
                db.SaveChanges();

                tx.Commit();
                return cotizacion.ID;
            }
        }

        public static void llenardgv(DataGridView datagrid)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from c in db.COTIZACION
                          where !c.ELIMINADO
                          orderby c.ID descending
                          select new
                          {
                              Id = c.ID,
                              Fecha = c.FECHA,
                              Cliente = c.CLIENTE,
                              Total = c.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }
        }

        public static void filtrardgv(DataGridView datagrid, string cliente, DateTime desde, DateTime hasta)
        {
            DateTime fin = hasta.Date.AddDays(1);
            DateTime ini = desde.Date;
            cliente = cliente ?? "";

            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from c in db.COTIZACION
                          where !c.ELIMINADO && c.CLIENTE.Contains(cliente) && c.FECHA >= ini && c.FECHA < fin
                          orderby c.ID descending
                          select new
                          {
                              Id = c.ID,
                              Fecha = c.FECHA,
                              Cliente = c.CLIENTE,
                              Total = c.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }
        }

        public static void llenardgvdetalles(DataGridView datagrid, long idCotizacion)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from d in db.COTIZACIONDETA
                          where d.IDCOTIZACION == idCotizacion
                          orderby d.ID
                          select new
                          {
                              Linea = d.ID,
                              Descripcion = d.DESCRIPCION,
                              Detalle = d.DETALLESAB,
                              Cantidad = d.CANTIDAD,
                              Precio = d.PRECIO,
                              Subtotal = d.SUBTOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }
        }

        public static List<COTIZACIONDETA> obtenerDetalles(long idCotizacion)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return db.COTIZACIONDETA.Where(d => d.IDCOTIZACION == idCotizacion).OrderBy(d => d.ID).ToList();
            }
        }

        public static COTIZACION obtener(long idCotizacion)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return db.COTIZACION.FirstOrDefault(c => c.ID == idCotizacion);
            }
        }

        /// <summary>Soft delete: solo marca la cotizacion como eliminada.</summary>
        public static bool eliminarCotizacion(long idCotizacion)
        {
            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    COTIZACION c = db.COTIZACION.FirstOrDefault(x => x.ID == idCotizacion && !x.ELIMINADO);
                    if (c == null)
                    {
                        return false;
                    }

                    c.ELIMINADO = true;
                    c.FECHAELIMINADO = DateTime.Now;
                    c.USUARIOELIMINO = Bs_Usuario.usuarioActual;
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Algo salio mal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }
    }
}
