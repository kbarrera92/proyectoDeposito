using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Entidad;
using System.Data.Entity;

namespace Negocio
{
    public class Bs_Venta
    {

        //Obtener el total de la ventas al crédito
        public static decimal gettotalventascredito()
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var pendientes = db.VENTASCREDITO.Where(x => x.COBRADA != true);
                    var totalVentas = pendientes.Sum(x => (decimal?)x.TOTAL) ?? 0m;
                    var totalAbonos = db.VENTASCREDITOABONO
                        .Where(a => pendientes.Any(v => v.ID == a.IDVENTACREDITO))
                        .Sum(a => (decimal?)a.IMPORTE) ?? 0m;
                    total = totalVentas - totalAbonos;
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        public static decimal gettotalventascreditopagadas(DateTime fecha)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var dia = fecha.Date;
                    var consulta = db.VENTASCREDITOABONO.Where(x => x.FECHA == dia).Sum(x => (decimal?)x.IMPORTE);
                    total = consulta ?? 0m;
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }


        public static decimal gettotalventascreditopagadasxfecha(DateTime fechai, DateTime fechaf)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var ini = fechai.Date;
                    var fin = fechaf.Date;
                    var consulta = db.VENTASCREDITOABONO.Where(x => x.FECHA >= ini && x.FECHA <= fin).Sum(x => (decimal?)x.IMPORTE);
                    total = consulta ?? 0m;
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        //Ventas al crédito: todas las pendientes y, opcionalmente, las cobradas cuyo cobro cae en el rango
        public static List<Negocio.DTOs.VentaCreditoDTO> obtenerventascredito(bool incluirCobradas, DateTime desde, DateTime hasta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var ini = desde.Date;
                var finExclusivo = hasta.Date.AddDays(1);

                var filas = (from v in db.VENTASCREDITO.AsNoTracking()
                             where v.COBRADA != true
                                   || (incluirCobradas && v.FECHACOBRO >= ini && v.FECHACOBRO < finExclusivo)
                             select new
                             {
                                 v.ID,
                                 v.FECHA,
                                 v.CONCEPTO,
                                 v.TOTAL,
                                 v.COBRADA,
                                 v.FECHACOBRO,
                                 ABONADO = db.VENTASCREDITOABONO
                                     .Where(a => a.IDVENTACREDITO == v.ID)
                                     .Sum(a => (decimal?)a.IMPORTE)
                             }).ToList();

                return filas.Select(f => new Negocio.DTOs.VentaCreditoDTO
                {
                    IdVenta = f.ID,
                    Fecha = f.FECHA,
                    Concepto = f.CONCEPTO ?? string.Empty,
                    Total = f.TOTAL ?? 0m,
                    Abonado = f.ABONADO ?? 0m,
                    FechaCobro = f.FECHACOBRO,
                    Cobrada = f.COBRADA == true
                })
                .OrderBy(v => v.Cobrada)
                .ThenBy(v => v.Cobrada ? DateTime.MaxValue : (v.Fecha ?? DateTime.MaxValue))
                .ThenByDescending(v => v.FechaCobro ?? DateTime.MinValue)
                .ThenBy(v => v.IdVenta)
                .ToList();
            }
        }

        //Abonos de una venta al crédito, del más reciente al más antiguo
        public static List<Negocio.DTOs.AbonoVentaCreditoDTO> obtenerabonosventacredito(int idVenta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var filas = (from a in db.VENTASCREDITOABONO.AsNoTracking()
                             where a.IDVENTACREDITO == idVenta
                             join u in db.USUARIO on a.USUARIO equals u.ID into gu
                             from u in gu.DefaultIfEmpty()
                             orderby a.FECHA descending, a.ID descending
                             select new { a.ID, a.FECHA, a.IMPORTE, NOMBRE = u.NOMBRE }).ToList();

                return filas.Select(f => new Negocio.DTOs.AbonoVentaCreditoDTO { Id = f.ID, Fecha = f.FECHA, Importe = f.IMPORTE, Usuario = f.NOMBRE ?? string.Empty }).ToList();
            }
        }

        public static void llenardgv(DataGridView dgv)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = db.VENTA.Join(db.USUARIO, sale => sale.USUARIO, user => user.ID, (sale, user) => new { sale, user })                    
                    .Select(n => new
                    {
                        n.sale.ID,
                        n.sale.FECHA,
                        n.sale.HORA,
                        n.user.NOMBRE,
                        n.sale.CONCEPTO,
                        n.sale.TOTAL
                    });

                dgv.DataSource = consulta.ToList();
            }
        }

        public static void llenardgvdetalles(DataGridView dgv, long nventa)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = db.VENTADETA.Join(db.PRODUCTO, det => det.IDPRODUCTO, ven => ven.ID, (det, ven) => new { det, ven })
                    .Where(x => x.det.VENTA == nventa)
                    .Select(n => new
                    {
                        n.det.ID,
                        n.det.IDPRODUCTO,
                        n.ven.DESCRIPCION,
                        n.det.CANTIDAD,
                        n.det.PRECIO,
                        n.det.SUBTOTAL,
                        OBSERVACIONES = n.det.DESCRIPCION
                    });

                dgv.DataSource = consulta.ToList();
            }
        }

        public static bool borrarventa(int id)
        {
            bool res = false;

            try
            {
                using (Entidad.DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = from ven in db.VENTA
                                   where ven.ID == id
                                   select ven;

                    foreach (var item in consulta)
                    {
                        db.VENTA.Remove(item);
                    }

                    db.SaveChanges();
                    res = true;
                }
            }
            catch (Exception)
            {

                res = false;
            }
            

            return res;
        }

        public static void llenardgvporusuario(DataGridView dgv, string us)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = db.VENTA.Join(db.USUARIO, sale => sale.USUARIO, user => user.ID, (sale, user) => new {sale, user})
                    .Where(m => m.user.NOMBRE.Contains(us))
                    .Select(n => new
                    {
                        n.sale.ID,
                        n.sale.FECHA,
                        n.sale.HORA,
                        n.user.NOMBRE,
                        n.sale.CONCEPTO,
                        n.sale.TOTAL
                    });

                dgv.DataSource = consulta.ToList();
            }
        }

        //Saldo pendiente de una venta al crédito: TOTAL - abonos
        public static decimal getsaldoventacredito(int venta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var total = db.VENTASCREDITO.Where(x => x.ID == venta).Select(x => x.TOTAL).FirstOrDefault() ?? 0m;
                var abonado = db.VENTASCREDITOABONO.Where(x => x.IDVENTACREDITO == venta).Sum(x => (decimal?)x.IMPORTE) ?? 0m;
                return total - abonado;
            }
        }

        //Registra un abono. Si el saldo queda en cero la venta pasa a cobrada.
        public static bool abonarventacredito(int venta, decimal importe, int? usuario)
        {
            if (importe <= 0)
                return false;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                using (var transaction = db.Database.BeginTransaction())
                {
                    var vc = db.VENTASCREDITO.FirstOrDefault(x => x.ID == venta);
                    if (vc == null || vc.COBRADA == true)
                        return false;

                    var abonado = db.VENTASCREDITOABONO.Where(x => x.IDVENTACREDITO == venta).Sum(x => (decimal?)x.IMPORTE) ?? 0m;
                    var saldo = (vc.TOTAL ?? 0m) - abonado;
                    if (importe > saldo)
                        return false;

                    db.VENTASCREDITOABONO.Add(new VENTASCREDITOABONO
                    {
                        IDVENTACREDITO = venta,
                        FECHA = DateTime.Today,
                        IMPORTE = importe,
                        USUARIO = usuario
                    });

                    if (importe == saldo)
                    {
                        vc.COBRADA = true;
                        vc.FECHACOBRO = DateTime.Today;
                    }

                    db.SaveChanges();
                    transaction.Commit();
                    return true;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        //Cobra el saldo restante de la venta
        public static bool cobrarventacredito(int venta)
        {
            var saldo = getsaldoventacredito(venta);
            if (saldo <= 0)
                return false;

            return abonarventacredito(venta, saldo, Bs_Usuario.usuarioActual);
        }

        public static void llenardgvporconcepto(DataGridView dgv, string con)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = db.VENTA.Join(db.USUARIO, sale => sale.USUARIO, user => user.ID, (sale, user) => new { sale, user })
                    .Where(m => m.sale.CONCEPTO.Contains(con))
                    .Select(n => new
                    {
                        n.sale.ID,
                        n.sale.FECHA,
                        n.sale.HORA,
                        n.user.NOMBRE,
                        n.sale.CONCEPTO,
                        n.sale.TOTAL
                    });

                dgv.DataSource = consulta.ToList();
            }
        }

        public static void llenardgvporfechas(DataGridView dgv, DateTime ini, DateTime fin)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = db.VENTA.Join(db.USUARIO, sale => sale.USUARIO, user => user.ID, (sale, user) => new { sale, user })
                    .Where(m => DbFunctions.TruncateTime(m.sale.FECHA) >= ini.Date && DbFunctions.TruncateTime(m.sale.FECHA) <= fin.Date)
                    .Select(n => new
                    {
                        n.sale.ID,
                        n.sale.FECHA,
                        n.sale.HORA,
                        n.user.NOMBRE,
                        n.sale.CONCEPTO,
                        n.sale.TOTAL
                    });

                dgv.DataSource = consulta.ToList();
            }
        }

        public static void llenardgvporfechascorte(DataGridView dgv, DateTime ini, DateTime fin)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {                
                var consulta1 = db.VENTADETA.Join(db.VENTA, vd => vd.VENTA, v => v.ID, (vd, v) => new { vd, v })
                    .Join(db.PRODUCTO, p => p.vd.IDPRODUCTO, pro => pro.ID, (p, pro) => new { p, pro })
                    .Where(m => DbFunctions.TruncateTime(m.p.v.FECHA) >= ini.Date && DbFunctions.TruncateTime(m.p.v.FECHA) <= fin.Date)
                    .Select(n => new
                    {
                        n.p.vd.ID,
                        n.pro.DESCRIPCION,
                        n.p.vd.CANTIDAD,
                        n.p.vd.PRECIO,
                        n.p.vd.SUBTOTAL
                    });

                dgv.DataSource = consulta1.ToList();
            }
        }

        public static bool registrarventa(VENTA venta)
        {
            bool estado = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.VENTA.Add(venta);
                    db.SaveChanges();
                    estado = true;
                }
                catch (Exception)
                {
                    

                }

            }
            return estado;

        }

        public static bool registrarsaldoenvase(HISTORIALENVASE histo)
        {
            bool estado = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.HISTORIALENVASE.Add(histo);
                    db.SaveChanges();
                    estado = true;
                }
                catch (Exception)
                {


                }

            }
            return estado;

        }

        public static bool registrarventacredito(VENTASCREDITO venta)
        {
            bool estado = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.VENTASCREDITO.Add(venta);
                    db.SaveChanges();
                    estado = true;
                }
                catch (Exception)
                {


                }

            }
            return estado;

        }

        public static void registrarbitacoraventa(BITACORAVENTASTRAB bit)
        {
            
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.BITACORAVENTASTRAB.Add(bit);
                    db.SaveChanges();
                    
                }
                catch (Exception)
                {


                }

            }
            

        }

        public static bool ValidaVentaCuadrada(int venta)
        {
            bool resp = false;
            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.VENTA.Where(p => p.ID == venta).Select(p => p.COBRADO).FirstOrDefault();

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

        public static bool borrardetallesventas(int venta)
        {
            bool resp = false;

            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = from ven in db.VENTADETA
                               where ven.VENTA == venta
                               select ven;

                foreach (var item in consulta)
                {
                    db.VENTADETA.Remove(item);
                }

                db.SaveChanges();
                resp = true;
            }

            return resp;
        }

        public static void registrardetalles(VENTADETA ventadeta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.VENTADETA.Add(ventadeta);
                    db.SaveChanges();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }

            }
        }

        public static void eliminarVenta(int id, int cob, decimal tot)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    var x = (from venta in db.VENTA
                            where venta.ID == id
                            select venta);

                    foreach (var item in x.ToList())
                    {
                        item.TOTAL = tot;
                        item.COBRADO = cob;
                    }
                    db.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }

        public static bool devolverenvase(int id)
        {
            bool success = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    var x = (from histo in db.HISTORIALENVASE
                             where histo.ID == id
                             select histo);

                    foreach (var item in x.ToList())
                    {
                        item.FECHADEVUELTO = DateTime.Today.Date;
                        
                    }
                    db.SaveChanges();
                    success = true;
                }
                catch (Exception)
                {

                    success = false;
                }
            }
            return success;
        }

        public static void cobrarVenta(int id, int cob)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    var x = (from venta in db.VENTA
                             where venta.ID == id
                             select venta);

                    foreach (var item in x.ToList())
                    {
                        
                        item.COBRADO = cob;
                    }
                    db.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }

        public static void eliminarpedido(int id, int cob)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    var x = (from venta in db.PEDIDO
                             where venta.ID == id
                             select venta);

                    foreach (var item in x.ToList())
                    {                        
                        item.REPCOBRO = cob;
                    }
                    db.SaveChanges();
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }

        public static decimal gettotalhoy(DateTime hoy)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.VENTA.Where(x => DbFunctions.TruncateTime(x.FECHA) == hoy).Sum(x => x.TOTAL);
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
                    var consulta = db.VENTA
                        .Where(x => DbFunctions.TruncateTime(x.FECHA) >= ini && DbFunctions.TruncateTime(x.FECHA) <= fin)
                        .Sum(x => x.TOTAL) ?? 0m;
                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }
    }
}
