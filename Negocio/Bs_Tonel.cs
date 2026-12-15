using System;
using System.Linq;
using System.Windows.Forms;
using Entidad;

namespace Negocio
{
    public class Bs_Tonel
    {
        public const int FILTRO_PENDIENTES = 0;
        public const int FILTRO_RECOGIDOS = 1;
        public const int FILTRO_TODOS = 2;

        // Producto ficticio (ID 0) para mostrar los toneles prestados como detalle del pedido
        public const int PRODUCTO_TONEL = 0;
        public const string DESCRIPCION_TONEL = "TONELES PRESTADOS";

        private const int ID_INVENTARIO = 1;

        public static int obtenerTotal()
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var inv = db.TONELINVENTARIO.FirstOrDefault(t => t.ID == ID_INVENTARIO);
                return inv == null ? 0 : inv.TOTAL;
            }
        }

        public static int obtenerPrestados()
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return prestados(db);
            }
        }

        public static int obtenerDisponibles()
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return disponibles(db);
            }
        }

        private static int prestados(DEPOSITOEntities1 db)
        {
            return db.PRESTAMOTONEL.Where(p => !p.RECOGIDO).Sum(p => (int?)p.CANTIDAD) ?? 0;
        }

        private static int disponibles(DEPOSITOEntities1 db)
        {
            var inv = db.TONELINVENTARIO.FirstOrDefault(t => t.ID == ID_INVENTARIO);
            int total = inv == null ? 0 : inv.TOTAL;
            return total - prestados(db);
        }

        /// <summary>Fija el total de toneles. Rechaza un total menor a los toneles actualmente prestados.</summary>
        public static bool actualizarTotal(int total)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                if (total < 0 || total < prestados(db))
                {
                    return false;
                }

                var inv = db.TONELINVENTARIO.FirstOrDefault(t => t.ID == ID_INVENTARIO);
                if (inv == null)
                {
                    db.TONELINVENTARIO.Add(new TONELINVENTARIO { ID = ID_INVENTARIO, TOTAL = total });
                }
                else
                {
                    inv.TOTAL = total;
                }

                db.SaveChanges();
                return true;
            }
        }

        /// <summary>Registra el prestamo de toneles de un pedido. Falla si no hay disponibilidad.</summary>
        public static bool prestar(long idPedido, int idCliente, int cantidad)
        {
            return registrarPrestamo(new PRESTAMOTONEL
            {
                IDPEDIDO = idPedido,
                IDCLIENTE = idCliente,
                CANTIDAD = cantidad
            });
        }

        /// <summary>Registra el prestamo de toneles de una venta (sin cliente, se identifica por el concepto).</summary>
        public static bool prestarVenta(long idVenta, string concepto, int cantidad)
        {
            return registrarPrestamo(new PRESTAMOTONEL
            {
                IDVENTA = idVenta,
                CONCEPTO = concepto,
                CANTIDAD = cantidad
            });
        }

        private static bool registrarPrestamo(PRESTAMOTONEL prestamo)
        {
            if (prestamo.CANTIDAD <= 0)
            {
                return false;
            }

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    if (prestamo.CANTIDAD > disponibles(db))
                    {
                        return false;
                    }

                    prestamo.FECHAPRESTAMO = DateTime.Now;
                    prestamo.RECOGIDO = false;
                    prestamo.USUARIO = Bs_Usuario.usuarioActual;
                    db.PRESTAMOTONEL.Add(prestamo);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public static bool marcarRecogido(int idPrestamo)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var prestamo = db.PRESTAMOTONEL.FirstOrDefault(p => p.ID == idPrestamo);
                if (prestamo == null || prestamo.RECOGIDO)
                {
                    return false;
                }

                prestamo.RECOGIDO = true;
                prestamo.FECHARECOGIDO = DateTime.Now;
                db.SaveChanges();
                return true;
            }
        }

        public static bool tienePrestamos(long idPedido)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return db.PRESTAMOTONEL.Any(p => p.IDPEDIDO == idPedido && p.FECHARECOGIDO == null);
            }
        }

        public static bool tienePrestamosVenta(long idVenta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                return db.PRESTAMOTONEL.Any(p => p.IDVENTA == idVenta);
            }
        }

        public static void llenardgv(DataGridView datagrid, int filtro)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = from p in db.PRESTAMOTONEL
                               join c in db.CLIENTE on p.IDCLIENTE equals c.ID into clientes
                               from c in clientes.DefaultIfEmpty()
                               select new { p, c };

                if (filtro == FILTRO_PENDIENTES)
                {
                    consulta = consulta.Where(x => !x.p.RECOGIDO);
                }
                else if (filtro == FILTRO_RECOGIDOS)
                {
                    consulta = consulta.Where(x => x.p.RECOGIDO);
                }

                var lst = consulta
                    .OrderByDescending(x => x.p.FECHAPRESTAMO)
                    .Select(x => new
                    {
                        Id = x.p.ID,
                        Origen = x.p.IDPEDIDO != null ? "Pedido " + x.p.IDPEDIDO : "Venta " + x.p.IDVENTA,
                        Cliente = x.c != null ? x.c.NOMBRE : x.p.CONCEPTO,
                        Cantidad = x.p.CANTIDAD,
                        FechaPrestamo = x.p.FECHAPRESTAMO,
                        Estado = x.p.RECOGIDO ? "Recogido" : "Pendiente",
                        FechaRecogido = x.p.FECHARECOGIDO
                    })
                    .ToList();

                datagrid.DataSource = lst;
            }
        }
    }
}
