using DL;
using EL;
using System;
using System.Collections.Generic;
using System.Linq;

//200,400,404
namespace BL
{
    public class Tienda
    {
        public static EL.Result GetAll()
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var listaTiendas = (from tiendaDB in context.Tienda
                                        select tiendaDB).ToList();

                    if (listaTiendas.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var item in listaTiendas)
                        {
                            EL.Tienda tienda = new EL.Tienda();
                            tienda.IdTienda = item.IdTienda;
                            tienda.Sucursal = item.Sucursal;
                            result.Objects.Add(tienda);
                        }

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron tiendas.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static EL.Result GetById(int idTienda)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var tiendaQuery = (from t in context.Tienda
                                       where t.IdTienda == idTienda
                                       select new EL.Tienda
                                       {
                                           IdTienda = t.IdTienda,
                                           Sucursal = t.Sucursal
                                       }).FirstOrDefault();

                    if (tiendaQuery != null)
                    {
                        result.Object = tiendaQuery;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró la tienda con el ID especificado.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static EL.Result Add(EL.Tienda tienda)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    DL.Tienda nuevaTienda = new DL.Tienda
                    {
                        Sucursal = tienda.Sucursal
                    };

                    context.Tienda.Add(nuevaTienda);
                    int rowsAffected = context.SaveChanges();

                    if (rowsAffected > 0)
                    {
                        result.Correct = true;
                        result.Object = nuevaTienda.IdTienda;
                        result.ErrorMessage = "La tienda se agregó correctamente.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se pudo agregar la tienda.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static EL.Result Update(EL.Tienda tienda)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from t in context.Tienda
                                 where t.IdTienda == tienda.IdTienda
                                 select t).SingleOrDefault();

                    if (query != null)
                    {
                        query.Sucursal = tienda.Sucursal;

                        int rowsAffected = context.SaveChanges();

                        if (rowsAffected > 0)
                        {
                            result.Correct = true;
                            result.ErrorMessage = "La tienda se actualizó correctamente.";
                        }
                        else
                        {
                            result.Correct = false;
                            result.ErrorMessage = "No se realizaron cambios en la tienda.";
                        }
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró la tienda a actualizar.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }

        public static EL.Result Delete(int idTienda)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from t in context.Tienda
                                 where t.IdTienda == idTienda
                                 select t).SingleOrDefault();

                    if (query != null)
                    {
                        context.Tienda.Remove(query);
                        int rowsAffected = context.SaveChanges();

                        if (rowsAffected > 0)
                        {
                            result.Correct = true;
                            result.ErrorMessage = "La tienda se eliminó correctamente.";
                        }
                        else
                        {
                            result.Correct = false;
                            result.ErrorMessage = "No se pudo eliminar la tienda.";
                        }
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró la tienda a eliminar.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.Ex = ex;
                result.ErrorMessage = ex.Message;
            }

            return result;
        }
    }
}
