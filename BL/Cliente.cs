using DL;
using EL;
using System;
using System.Collections.Generic;
using System.Linq;

namespace BL
{
    public class Cliente
    {
        public static EL.Result GetAll()
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from c in context.Clientes
                                 select c).ToList();

                    if (query.Count > 0)
                    {
                        result.Objects = new List<object>();

                        foreach (var item in query)
                        {
                            EL.Cliente cliente = new EL.Cliente
                            {
                                IdCliente = item.IdCliente,
                                Nombre = item.Nombre,
                                Apellidos = item.Apellidos
                            };

                            result.Objects.Add(cliente);
                        }

                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontraron clientes.";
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

        public static EL.Result GetById(int idCliente)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = (from c in context.Clientes
                                  where c.IdCliente == idCliente
                                  select new EL.Cliente
                                  {
                                      IdCliente = c.IdCliente,
                                      Nombre = c.Nombre,
                                      Apellidos = c.Apellidos
                                  }).FirstOrDefault();

                    if (entity != null)
                    {
                        result.Object = entity;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró el cliente.";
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

        public static EL.Result Add(EL.Cliente cliente)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    DL.Clientes entity = new DL.Clientes
                    {
                        Nombre = cliente.Nombre,
                        Apellidos = cliente.Apellidos
                    };

                    context.Clientes.Add(entity);
                    int rows = context.SaveChanges();

                    if (rows > 0)
                    {
                        result.Correct = true;
                        result.Object = entity.IdCliente;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se pudo insertar el cliente.";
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

        public static EL.Result Update(EL.Cliente cliente)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = context.Clientes.SingleOrDefault(c => c.IdCliente == cliente.IdCliente);

                    if (entity != null)
                    {
                        entity.Nombre = cliente.Nombre;
                        entity.Apellidos = cliente.Apellidos;

                        int rows = context.SaveChanges();
                        result.Correct = rows > 0;
                        result.ErrorMessage = rows > 0 ? null : "No se pudo actualizar el cliente.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Cliente no encontrado.";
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

        public static EL.Result Delete(int idCliente)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var entity = context.Clientes.SingleOrDefault(c => c.IdCliente == idCliente);

                    if (entity != null)
                    {
                        context.Clientes.Remove(entity);
                        int rows = context.SaveChanges();

                        result.Correct = rows > 0;
                        result.ErrorMessage = rows > 0 ? null : "No se pudo eliminar el cliente.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró el cliente para eliminar.";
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

        public static EL.Result ComprarArticulos(int idCliente, List<EL.Articulo> articulos)
        {
            EL.Result result = new EL.Result();
            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    bool sinStock = false;
                    string articuloSinStock = "";

                    foreach (var articulo in articulos)
                    {
                        var entity = context.Articulos.SingleOrDefault(a => a.IdArticulo == articulo.IdArticulo);

                        if (entity != null && entity.Stock > 0)
                        {
                            entity.Stock -= 1;
                        }
                        else
                        {
                            sinStock = true;
                            articuloSinStock = articulo.Descripcion;
                            break;
                        }
                    }

                    if (sinStock)
                    {
                        result.Correct = false;
                        result.ErrorMessage = $"El artículo '{articuloSinStock}' no tiene stock disponible.";
                        return result;
                    }

                    int rows = context.SaveChanges();
                    result.Correct = rows > 0;
                    result.ErrorMessage = rows > 0 ? "Compra realizada con éxito." : "No se pudo completar la compra.";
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
