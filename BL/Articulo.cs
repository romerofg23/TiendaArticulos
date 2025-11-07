using DL;
using EL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL
{
    public class Articulo
    {
        public static EL.Result GetAll()
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from a in context.Articulos
                                 select new EL.Articulo
                                 {
                                     IdArticulo = a.IdArticulo,
                                     Codigo = a.Codigo,
                                     Descripcion = a.Descripcion,
                                     Precio = a.Precio,
                                     Stock = a.Stock
                                 }).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = query.Cast<object>().ToList();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron artículos.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static EL.Result GetById(int idArticulo)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = (from a in context.Articulos
                                  where a.IdArticulo == idArticulo
                                  select new EL.Articulo
                                  {
                                      IdArticulo = a.IdArticulo,
                                      Codigo = a.Codigo,
                                      Descripcion = a.Descripcion,
                                      Precio = a.Precio,
                                      Stock = a.Stock
                                  }).FirstOrDefault();

                    if (entity != null)
                    {
                        result.Object = entity;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró el artículo.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static EL.Result Add(EL.Articulo articulo)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    DL.Articulos entity = new DL.Articulos
                    {
                        Codigo = articulo.Codigo,
                        Descripcion = articulo.Descripcion,
                        Precio = articulo.Precio,
                        Stock = articulo.Stock
                    };

                    context.Articulos.Add(entity);
                    int rows = context.SaveChanges();

                    result.Correct = rows > 0;
                    result.ErrorMessage = rows > 0 ? null : "No se pudo insertar el artículo.";
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
        public static EL.Result Update(EL.Articulo articulo)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = context.Articulos.SingleOrDefault(a => a.IdArticulo == articulo.IdArticulo);

                    if (entity != null)
                    {
                        entity.Codigo = articulo.Codigo;
                        entity.Descripcion = articulo.Descripcion;
                        entity.Precio = articulo.Precio;
                        entity.Stock = articulo.Stock;

                        int rows = context.SaveChanges();
                        result.Correct = rows > 0;
                        result.ErrorMessage = rows > 0 ? null : "No se pudo actualizar el artículo.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Artículo no encontrado.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static EL.Result Delete(int idArticulo)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = context.Articulos.SingleOrDefault(a => a.IdArticulo == idArticulo);

                    if (entity != null)
                    {
                        context.Articulos.Remove(entity);
                        int rows = context.SaveChanges();
                        result.Correct = rows > 0;
                        result.ErrorMessage = rows > 0 ? null : "No se pudo eliminar el artículo.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró el artículo para eliminar.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static EL.Result GetByTienda(int idTienda)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from a in context.Articulos
                                 join at in context.ArticuloTienda on a.IdArticulo equals at.IdArticulo
                                 join t in context.Tienda on at.IdTienda equals t.IdTienda
                                 where t.IdTienda == idTienda
                                 select new EL.Articulo
                                 {
                                     IdArticulo = a.IdArticulo,
                                     Codigo = a.Codigo,
                                     Descripcion = a.Descripcion,
                                     Precio = a.Precio,
                                     Stock = a.Stock,
                                     IdTienda = t.IdTienda,
                                     NombreTienda = t.Sucursal
                                 }).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = query.Cast<object>().ToList();
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron artículos para esta tienda.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }

        public static EL.Result AsignarArticuloTienda(int idArticulo, int idTienda)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    bool existe = context.ArticuloTienda.Any(at => at.IdArticulo == idArticulo && at.IdTienda == idTienda);

                    if (!existe)
                    {
                        DL.ArticuloTienda nueva = new DL.ArticuloTienda
                        {
                            IdArticulo = idArticulo,
                            IdTienda = idTienda
                        };
                        context.ArticuloTienda.Add(nueva);

                        int rows = context.SaveChanges();
                        result.Correct = rows > 0;
                        result.ErrorMessage = rows > 0 ? null : "No se pudo asignar el artículo a la tienda.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "El artículo ya está asignado a esta tienda.";
                    }
                }
            }
            catch (Exception ex)
            {
                result.Correct = false;
                result.ErrorMessage = ex.Message;
                result.Ex = ex;
            }

            return result;
        }
    }
}
