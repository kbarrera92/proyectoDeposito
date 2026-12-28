using System;
using System.Collections.Generic;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows.Forms;
using Entidad;
using Negocio.DTOs;
using System.Data.Entity;

namespace Negocio
{
    public class Bs_Compra
    {
        public static decimal gettotalhoy(DateTime hoy)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.COMPRA.Where(x => DbFunctions.TruncateTime(x.FECHACOMPRA) == hoy && x.FORMAPAGO == 1 && (x.TIPO == 0 || x.TIPO == null)).Sum(x => x.TOTAL);



                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        //Por fechas
        public static decimal gettotalhoyporfechas(DateTime ini, DateTime fin)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.COMPRA
                        .Where(x => DbFunctions.TruncateTime(x.FECHACOMPRA) >= ini && DbFunctions.TruncateTime(x.FECHACOMPRA) <= fin && x.FORMAPAGO == 1 && (x.TIPO == 0 || x.TIPO == null))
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

        //Obtner el total de las cxp
        public static decimal gettotalcxp()
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.CUENTAXPAGAR.Sum(x => x.SALDO);
                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }

        //Obtener total de cuentas por pagar
        //Hoy

        public static decimal gettotalhoycxp(DateTime hoy)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.CXPABONO
                        .Where(x => DbFunctions.TruncateTime(x.FECHA) == hoy && x.TIPO == "N")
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

        //Por fechas
        public static decimal gettotalhoyporfechascxp(DateTime ini, DateTime fin)
        {
            decimal total = 0;

            try
            {
                using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
                {
                    var consulta = db.CXPABONO
                        .Where(x => DbFunctions.TruncateTime(x.FECHA) >= ini && DbFunctions.TruncateTime(x.FECHA) <= fin && x.TIPO == "N")
                        .Sum(x => (decimal?)(x.IMPORTE ?? 0m)) ?? 0m;
                    total = Convert.ToDecimal(consulta);
                }


            }
            catch (Exception e)
            {

                MessageBox.Show(e.Message);
            }

            return total;
        }


        //Detalle de los abonos que conforman el total de gettotalhoyporfechascxp (mismo filtro)
        public static List<AbonoCxpDTO> obtenerAbonosCxp(DateTime ini, DateTime fin)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var filas = (from a in db.CXPABONO
                             where DbFunctions.TruncateTime(a.FECHA) >= ini
                                   && DbFunctions.TruncateTime(a.FECHA) <= fin
                                   && a.TIPO == "N"
                             join c in db.CUENTAXPAGAR on a.IDCXP equals (int?)c.IDCUENTA into cj
                             from cxp in cj.DefaultIfEmpty()
                             join co in db.COMPRA on cxp.COMPRA equals (long?)co.ID into coj
                             from compra in coj.DefaultIfEmpty()
                             join p in db.PROVEEDOR on compra.PROVEEDOR equals (int?)p.ID into pj
                             from prov in pj.DefaultIfEmpty()
                             orderby a.FECHA, a.ID
                             select new
                             {
                                 a.ID,
                                 a.FECHA,
                                 a.IDCXP,
                                 Proveedor = prov.NOMBRE,
                                 Documento = compra.DOCUMENTO,
                                 a.NORECIBO,
                                 a.IMPORTE
                             }).ToList();

                return filas.Select(f => new AbonoCxpDTO
                {
                    IdAbono = f.ID,
                    Fecha = f.FECHA,
                    IdCuenta = f.IDCXP,
                    Proveedor = f.Proveedor ?? string.Empty,
                    DocumentoCompra = f.Documento ?? string.Empty,
                    NoRecibo = f.NORECIBO ?? string.Empty,
                    Importe = f.IMPORTE ?? 0m
                }).ToList();
            }
        }

        public static void llenarcmb(ComboBox combo)
        {
            using (DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var lst = (from a in db.FORMAPAGO
                           select new
                           {
                               Codigo = a.ID,
                               Descripcion = a.DESCRIPCION

                           }).ToList();

                combo.DataSource = lst;
                combo.ValueMember = "Codigo";
                combo.DisplayMember = "Descripcion";

            }
        }

        public static void llenardgvcompras(DataGridView datagrid)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from compras in db.COMPRA
                          join prov in db.PROVEEDOR
                          on compras.PROVEEDOR equals prov.ID
                          join fp in db.FORMAPAGO
                          on compras.FORMAPAGO equals fp.ID
                          select new
                          {
                              compras.ID,
                              compras.FECHACOMPRA,
                              compras.HORA,
                              compras.FECHAPAGO,
                              compras.PROVEEDOR,
                              prov.NOMBRE,
                              compras.USUARIO,
                              compras.DOCUMENTO,
                              compras.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }

        }

        public static void llenardgvcompras1(DataGridView datagrid, string prove)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from compras in db.COMPRA
                          join prov in db.PROVEEDOR
                          on compras.PROVEEDOR equals prov.ID
                          join fp in db.FORMAPAGO
                          on compras.FORMAPAGO equals fp.ID
                          where prov.NOMBRE.Contains(prove)
                          select new
                          {
                              compras.ID,
                              compras.FECHACOMPRA,
                              compras.HORA,
                              compras.FECHAPAGO,
                              compras.PROVEEDOR,
                              prov.NOMBRE,
                              compras.USUARIO,
                              compras.DOCUMENTO,
                              compras.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }

        }

        public static void llenardgvcompras2(DataGridView datagrid, string docu)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from compras in db.COMPRA
                          join prov in db.PROVEEDOR
                          on compras.PROVEEDOR equals prov.ID
                          join fp in db.FORMAPAGO
                          on compras.FORMAPAGO equals fp.ID
                          where compras.DOCUMENTO.Contains(docu)
                          select new
                          {
                              compras.ID,
                              compras.FECHACOMPRA,
                              compras.HORA,
                              compras.FECHAPAGO,
                              compras.PROVEEDOR,
                              prov.NOMBRE,
                              compras.USUARIO,
                              compras.DOCUMENTO,
                              compras.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }

        }

        public static void llenardgvcompras3(DataGridView datagrid, DateTime fechaini, DateTime fechafin)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from compras in db.COMPRA
                          join prov in db.PROVEEDOR
                          on compras.PROVEEDOR equals prov.ID
                          join fp in db.FORMAPAGO
                          on compras.FORMAPAGO equals fp.ID
                          where compras.FECHACOMPRA >= fechaini.Date && compras.FECHACOMPRA <= fechafin.Date
                          select new
                          {
                              compras.ID,
                              compras.FECHACOMPRA,
                              compras.HORA,
                              compras.FECHAPAGO,
                              compras.PROVEEDOR,
                              prov.NOMBRE,
                              compras.USUARIO,
                              compras.DOCUMENTO,
                              compras.TOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }

        }

        public static double calculartotal(DataGridView datagrid, short columna)
        {
            double total = 0;

            foreach  (DataGridViewRow row in datagrid.Rows)
            {
                total += double.Parse(row.Cells[columna].Value.ToString());
            }

            return total;
        }

        public static void llenardgvcomprasdet(DataGridView datagrid, long compra)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from compras in db.COMPRADETA
                          join producto in db.PRODUCTO
                          on compras.IDPRODUCTO equals producto.ID
                          where compras.IDCOMPRA == compra
                          select new
                          {
                              compras.ID,
                              compras.IDPRODUCTO,
                              producto.DESCRIPCION,
                              compras.PRECIO,
                              compras.CANTIDAD,
                              compras.SUBTOTAL
                          };

                datagrid.DataSource = lst.ToList();
            }

        }


        public static string getdatosproveedor(string nit)
        {
            string nombreprov = "";
            using (DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var consulta = db.PROVEEDOR.Where(x => x.NIT.Equals(nit)).Select(x => x.NOMBRE);

                if (consulta.Count() > 0)
                {
                    foreach (var item in consulta)
                    {
                        nombreprov = item;
                    }
                }
                
                return nombreprov;
            }
        }

        public static int getdatosproveedor1(string nit)
        {
            int nombreprov = 0;
            using (DEPOSITOEntities1 db = new Entidad.DEPOSITOEntities1())
            {
                var consulta = db.PROVEEDOR.Where(x => x.NIT.Equals(nit)).Select(x => x.ID);

                if (consulta.Count() > 0)
                {
                    foreach (var item in consulta)
                    {
                        nombreprov = item;
                    }
                }

                return nombreprov;
            }
        }

        public static void filtrardgv(DataGridView datagrid, string desc)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var lst = from prod in db.PRODUCTO
                          where prod.ESTADO == true && prod.DESCRIPCION.Contains(desc)
                          select new
                          {
                              Codigo = prod.ID,
                              Descripcion = prod.DESCRIPCION,
                              Costo = prod.COSTO,
                              Precio = prod.PRECIO,
                              Presentacion = prod.PRESENTACION,
                              Marca = prod.MARCA,
                              Existencia = prod.EXISTENCIA
                          };

                datagrid.DataSource = lst.ToList();

            }
        }

        public static bool registrarcompra(COMPRA compra)
        {
            bool estado = false;
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                using (var transaccion = db.Database.BeginTransaction())
                {
                    try
                    {
                        db.COMPRA.Add(compra);
                        db.SaveChanges();
                        
                        estado = true;
                        transaccion.Commit();
                    }
                    catch (DbEntityValidationException e)
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }
                    

            }
            return estado;
            
        }

        public static void registrardetalles(COMPRADETA compradeta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                try
                {
                    db.COMPRADETA.Add(compradeta);
                    db.SaveChanges();
                }
                catch (Exception)
                {

                }
                
            }
        }

        public static List<CuentaPagarDTO> obtenercxp()
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var filas = (from cxp in db.CUENTAXPAGAR
                             join compra in db.COMPRA
                             on cxp.COMPRA equals compra.ID
                             join prov in db.PROVEEDOR
                             on compra.PROVEEDOR equals prov.ID
                             select new
                             {
                                 cxp.IDCUENTA,
                                 prov.NOMBRE,
                                 compra.FECHACOMPRA,
                                 compra.FECHAPAGO,
                                 cxp.TOTAL,
                                 cxp.SALDO
                             }).ToList();

                return filas.Select(f => new CuentaPagarDTO
                {
                    IdCuenta = f.IDCUENTA,
                    Proveedor = f.NOMBRE ?? string.Empty,
                    FechaCompra = f.FECHACOMPRA,
                    FechaLimite = f.FECHAPAGO,
                    Total = f.TOTAL ?? 0m,
                    Saldo = f.SALDO ?? 0m
                })
                .OrderBy(c => c.Pagada)
                .ThenBy(c => c.FechaLimite ?? DateTime.MaxValue)
                .ToList();
            }
        }

        public static void mostrarcxpabonos(DataGridView dataGrid, int idcuenta)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                var consulta = from cxp in db.CXPABONO
                               where cxp.IDCXP == idcuenta
                               orderby cxp.FECHA descending
                               select new                              
                               {
                                   cxp.ID,
                                   cxp.FECHA,
                                   cxp.IMPORTE,
                                   cxp.NORECIBO
                               };

                dataGrid.DataSource = consulta.ToList();
            }
        }

        public static void abonaracuenta(CXPABONO abono)
        {
            using (DEPOSITOEntities1 db = new DEPOSITOEntities1())
            {
                db.CXPABONO.Add(abono);
                db.SaveChanges();
            }
        }
    }
}
