using DL;
using EL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL
{
    public class Articulo
    {
        public static List<EL.Articulo> GetAll()
        {
            using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
            {
                var lista = (from a in context.Articulos
                             select new EL.Articulo
                             {
                                 IdArticulo = a.IdArticulo,
                                 Codigo = a.Codigo,
                                 Descripcion = a.Descripcion,
                                 Precio = a.Precio,
                                 Stock = a.Stock
                             }).ToList();

                return lista;
            }
        }

        public static EL.Articulo GetById(int idArticulo)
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

                return entity;
            }
        }

        public static bool Add(EL.Articulo articulo)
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
                return context.SaveChanges() > 0;
            }
        }

        public static bool Update(EL.Articulo articulo)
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
                    return context.SaveChanges() > 0;
                }

                return false;
            }
        }

        public static bool Delete(int idArticulo)
        {
            using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
            {
                var entity = context.Articulos.SingleOrDefault(a => a.IdArticulo == idArticulo);

                if (entity != null)
                {
                    context.Articulos.Remove(entity);
                    return context.SaveChanges() > 0;
                }

                return false;
            }
        }

        public static List<EL.Articulo> GetByTienda(int idTienda)
        {
            using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
            {
                var lista = (from a in context.Articulos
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

                return lista;
            }
        }

        public static bool AsignarArticuloTienda(int idArticulo, int idTienda)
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
                    return context.SaveChanges() > 0;
                }

                return false;
            }
        }
    }
}
