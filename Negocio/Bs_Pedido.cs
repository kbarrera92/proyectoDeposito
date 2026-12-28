using System;
using System.Linq;
using Entidad;
using System.Windows.Forms;
using System.Data.Entity;
using System.Data;

namespace Negocio
{
    public class Bs_Pedido
    {
        public static bool crearAbono(ABONOASALDO abono)
        {
            bool status = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.ABONOASALDO.Add(abono);
                    db.SaveChanges();
                    status = true;
                }
                catch (Exception)
                {

                    throw;
                }

            }
            return status;
        }

        public static void registrardetalles(AUTOVENTADETA2 ventadeta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.AUTOVENTADETA2.Add(ventadeta);
                    db.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }

            }
        }

        public static void registrardetalles2(AUTOVENTADETA2 ventadeta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.AUTOVENTADETA2.Add(ventadeta);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);

                }

            }
        }

        //Listar pedido
        public static void llenardgv(DataGridView datagrid)
        {
            using (Entidad.DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var lst = from pedido in db.PEDIDO
                          join cliente in db.CLIENTE
                          on pedido.CLIENTE equals cliente.ID
                          where !pedido.ELIMINADO
                          select new
                          {
                              Id = pedido.ID,
                              Fecha = pedido.FECHA,
                              Cliente = cliente.NOMBRE,
                              Total = pedido.TOTAL,
                              IdCliente = cliente.ID
                          };

                datagrid.DataSource = lst.ToList();

            }
        }

        public static void llenardgvpedxrep(DataGridView datagrid, DateTime fecha, int repar)
        {
            using (Entidad.DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var lst = from pedido in db.PEDIDO
                          join cliente in db.CLIENTE
                          on pedido.CLIENTE equals cliente.ID
                          join rep in db.REPARTIDOR
                          on pedido.REPCOBRO equals rep.ID
                          join bit in db.BIT_ABONOSYSALDOS
                          on pedido.ID equals bit.PEDIDO
                          where pedido.FECHA == fecha && rep.ID == repar && !pedido.ELIMINADO
                          select new
                          {
                              Id = pedido.ID,
                              Fecha = pedido.FECHA,
                              Cliente = cliente.NOMBRE,
                              Repartidor = rep.NOMBRE == null ? "" : rep.NOMBRE,
                              Total = pedido.TOTAL,
                              Cobrado = bit.COBRADO
                          };

                datagrid.DataSource = lst.ToList();

            }
        }

        public static void filtrardgv(DataGridView datagrid, string nombre)
        {
            using (Entidad.DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var lst = from pedido in db.PEDIDO
                          join cliente in db.CLIENTE
                          on pedido.CLIENTE equals cliente.ID
                          where cliente.NOMBRE.Contains(nombre) && !pedido.ELIMINADO
                          select new
                          {
                              Id = pedido.ID,
                              Fecha = pedido.FECHA,
                              Cliente = cliente.NOMBRE,
                              Total = pedido.TOTAL,
                              IdCliente = cliente.ID
                          };

                datagrid.DataSource = lst.ToList();

            }
        }

        public static void llenardgvdetalles(DataGridView datagrid, int pedido)
        {
            using (Entidad.DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var lst = from det in db.PEDIDODETA
                          join producto in db.PRODUCTO
                          on det.IDPRODUCTO equals producto.ID
                          where det.IDPEDIDO.Equals(pedido)
                          select new
                          {
                              det.ID,
                              det.IDPRODUCTO,
                              producto.DESCRIPCION,
                              det.CANTIDAD,
                              det.PRECIO,
                              det.SUBTOTAL,
                              det.DETALLESAB
                          };

                datagrid.DataSource = lst.ToList();

            }
        }

        public static bool Validapedidocuadrado(int pedido)
        {
            bool resp = false;
            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.PEDIDO.Where(p => p.ID == pedido).Select(p => p.REPCOBRO).FirstOrDefault();

                    if (!(consulta is null))
                        resp = true;
                }
            }
            catch
            {
                throw;
            }

            return resp;
        }

        private static void moverStock(DEPOSITOEntities1 db, int? idProducto, decimal cantidad)
        {
            // El producto de toneles es ficticio: no tiene stock.
            if (idProducto == null || idProducto == Bs_Tonel.PRODUCTO_TONEL || cantidad == 0)
            {
                return;
            }

            db.Database.ExecuteSqlCommand(
                "UPDATE PRODUCTO SET EXISTENCIA = ISNULL(EXISTENCIA, 0) + @p0 WHERE ID = @p1",
                cantidad, idProducto.Value);
        }

        private static void moverSaldo(DEPOSITOEntities1 db, int? idCliente, decimal importe)
        {
            if (idCliente == null || importe == 0)
            {
                return;
            }

            db.Database.ExecuteSqlCommand(
                "UPDATE CLIENTE SET SALDO = ISNULL(SALDO, 0) + @p0 WHERE ID = @p1",
                importe, idCliente.Value);
        }

        /// <summary>
        /// Registra el pedido con sus detalles en una sola transaccion: descuenta el stock
        /// y carga el total al saldo del cliente. Devuelve el ID del pedido. Lanza excepcion si falla.
        /// </summary>
        public static long registrarPedido(PEDIDO pedido, System.Collections.Generic.List<PEDIDODETA> detalles)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            using (var tx = db.Database.BeginTransaction())
            {
                db.PEDIDO.Add(pedido);
                db.SaveChanges();

                int numero = 1;
                foreach (PEDIDODETA detalle in detalles)
                {
                    detalle.ID = numero++;
                    detalle.IDPEDIDO = pedido.ID;
                    db.PEDIDODETA.Add(detalle);
                    moverStock(db, detalle.IDPRODUCTO, -(detalle.CANTIDAD ?? 0m));
                }
                db.SaveChanges();

                if (pedido.CLIENTE != null)
                {
                    db.Database.ExecuteSqlCommand(
                        "UPDATE CLIENTE SET SALDOANTERIOR = SALDO, SALDO = ISNULL(SALDO, 0) + @p0 WHERE ID = @p1",
                        pedido.TOTAL ?? 0m, pedido.CLIENTE.Value);
                }

                tx.Commit();
                return pedido.ID;
            }
        }

        /// <summary>Borra un detalle del pedido: regresa el stock, recalcula el total del pedido y descuenta el subtotal del saldo.</summary>
        public static bool eliminarDetalle(int idDetalle, long idPedido)
        {
            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                using (var tx = db.Database.BeginTransaction())
                {
                    PEDIDODETA detalle = db.PEDIDODETA.FirstOrDefault(d => d.ID == idDetalle && d.IDPEDIDO == idPedido);
                    PEDIDO pedido = db.PEDIDO.FirstOrDefault(p => p.ID == idPedido && !p.ELIMINADO);
                    if (detalle == null || pedido == null)
                    {
                        return false;
                    }

                    moverStock(db, detalle.IDPRODUCTO, detalle.CANTIDAD ?? 0m);
                    moverSaldo(db, pedido.CLIENTE, -(detalle.SUBTOTAL ?? 0m));

                    db.PEDIDODETA.Remove(detalle);
                    db.SaveChanges();

                    db.Database.ExecuteSqlCommand(
                        "UPDATE PEDIDO SET TOTAL = (SELECT ISNULL(SUM(SUBTOTAL), 0) FROM PEDIDODETA WHERE IDPEDIDO = @p0) WHERE ID = @p0",
                        idPedido);

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Algo salio mal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        /// <summary>
        /// Soft delete: marca el pedido como eliminado, regresa el stock y descuenta del saldo del cliente,
        /// todo en una transaccion. Los detalles se conservan como historial.
        /// </summary>
        public static bool eliminarPedido(long idPedido)
        {
            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                using (var tx = db.Database.BeginTransaction())
                {
                    PEDIDO pedido = db.PEDIDO.FirstOrDefault(p => p.ID == idPedido && !p.ELIMINADO);
                    if (pedido == null)
                    {
                        return false;
                    }

                    var detalles = db.PEDIDODETA.Where(d => d.IDPEDIDO == idPedido).ToList();

                    foreach (var grupo in detalles.GroupBy(d => d.IDPRODUCTO))
                    {
                        moverStock(db, grupo.Key, grupo.Sum(d => d.CANTIDAD ?? 0m));
                    }

                    moverSaldo(db, pedido.CLIENTE, -detalles.Sum(d => d.SUBTOTAL ?? 0m));

                    pedido.ELIMINADO = true;
                    pedido.FECHAELIMINADO = DateTime.Now;
                    pedido.USUARIOELIMINO = Bs_Usuario.usuarioActual;
                    db.SaveChanges();

                    tx.Commit();
                    return true;
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("Error: " + e.Message, "Algo salio mal", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        //Obtener total de PEDIDOS
        public static decimal gettotalhoy(DateTime hoy)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.PEDIDO.Where(x => !x.ELIMINADO && DbFunctions.TruncateTime(x.FECHA) == hoy).Sum(x => x.TOTAL);
                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        public static decimal gettotalxfechas(DateTime ini, DateTime fin)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.PEDIDO
                        .Where(x => !x.ELIMINADO && DbFunctions.TruncateTime(x.FECHA) >= ini && DbFunctions.TruncateTime(x.FECHA) <= fin)
                        .Sum(x => x.TOTAL) ?? 0m;
                    total = consulta;
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        //Obtener total de ABONOS A SALDO
        public static decimal gettotalhoyabonos(DateTime hoy)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.ABONOASALDO.Where(x => DbFunctions.TruncateTime(x.FECHA) == hoy).Sum(x => x.IMPORTE);
                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        public static decimal gettotalxfechasabonos(DateTime ini, DateTime fin)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.ABONOASALDO
                        .Where(x => DbFunctions.TruncateTime(x.FECHA) >= ini && DbFunctions.TruncateTime(x.FECHA) <= fin)
                        .Sum(x => x.IMPORTE) ?? 0m;

                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        //Detalle de los abonos que conforman el total de gettotalxfechasabonos (mismo filtro)
        public static System.Collections.Generic.List<Negocio.DTOs.AbonoSaldoDTO> obtenerAbonosSaldo(DateTime ini, DateTime fin)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var filas = (from a in db.ABONOASALDO
                             where DbFunctions.TruncateTime(a.FECHA) >= ini
                                   && DbFunctions.TruncateTime(a.FECHA) <= fin
                             join c in db.CLIENTE on a.CLIENTE equals (int?)c.ID into cj
                             from cli in cj.DefaultIfEmpty()
                             orderby a.FECHA, a.ID
                             select new
                             {
                                 a.ID,
                                 a.FECHA,
                                 a.CLIENTE,
                                 Nombre = cli.NOMBRE,
                                 a.IMPORTE
                             }).ToList();

                return filas.Select(f => new Negocio.DTOs.AbonoSaldoDTO
                {
                    IdAbono = f.ID,
                    Fecha = f.FECHA,
                    IdCliente = f.CLIENTE,
                    Cliente = f.Nombre ?? string.Empty,
                    Importe = f.IMPORTE ?? 0m
                }).ToList();
            }
        }

        public static long? ObtenerIdPedido(int idAbono)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var abono = db.BIT_ABONOSYSALDOS.FirstOrDefault(a => a.ID == idAbono);
                if (abono == null) return null;

                if (abono.PEDIDO.HasValue)
                {
                    bool existe = db.PEDIDO.Any(p => p.ID == abono.PEDIDO.Value && !p.ELIMINADO);
                    if (existe) return abono.PEDIDO.Value;
                }

                var pedido = db.PEDIDO.FirstOrDefault(p =>
                    !p.ELIMINADO &&
                    p.CLIENTE == abono.IDCLUENTE &&
                    p.FECHA == abono.FECHA &&
                    p.TOTAL == abono.TOTAL);

                return pedido?.ID;
            }
        }
    }
}
