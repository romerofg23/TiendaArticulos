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
                    var listaClientes = (from c in context.Clientes
                                         select new EL.Cliente
                                         {
                                             IdCliente = c.IdCliente,
                                             Nombre = c.Nombre,
                                             Apellidos = c.Apellidos
                                         }).ToList();

                    if (listaClientes.Count > 0)
                    {
                        result.Objects = listaClientes.Cast<object>().ToList();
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
                    var clienteDB = (from c in context.Clientes
                                     where c.IdCliente == idCliente
                                     select new EL.Cliente
                                     {
                                         IdCliente = c.IdCliente,
                                         Nombre = c.Nombre,
                                         Apellidos = c.Apellidos
                                     }).FirstOrDefault();

                    if (clienteDB != null)
                    {
                        result.Object = clienteDB;
                        result.Correct = true;
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se encontró el cliente con el ID especificado.";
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
                    DL.Clientes nuevoCliente = new DL.Clientes
                    {
                        Nombre = cliente.Nombre,
                        Apellidos = cliente.Apellidos
                    };

                    context.Clientes.Add(nuevoCliente);
                    int rows = context.SaveChanges();

                    if (rows > 0)
                    {
                        result.Correct = true;
                        result.Object = nuevoCliente.IdCliente;
                        result.ErrorMessage = "Cliente agregado correctamente.";
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "No se pudo agregar el cliente.";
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

        public static EL.Result Update(EL.Cliente cliente)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from c in context.Clientes
                                 where c.IdCliente == cliente.IdCliente
                                 select c).SingleOrDefault();

                    if (query != null)
                    {
                        query.Nombre = cliente.Nombre;
                        query.Apellidos = cliente.Apellidos;

                        int rows = context.SaveChanges();

                        if (rows > 0)
                        {
                            result.Correct = true;
                            result.ErrorMessage = "Cliente actualizado correctamente.";
                        }
                        else
                        {
                            result.Correct = false;
                            result.ErrorMessage = "No se realizaron cambios en el cliente.";
                        }
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Cliente no encontrado para actualizar.";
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

        public static EL.Result Delete(int idCliente)
        {
            EL.Result result = new EL.Result();

            try
            {
                using (DL.GeovaniF_TiendaArticulosContext context = new DL.GeovaniF_TiendaArticulosContext())
                {
                    var query = (from c in context.Clientes
                                 where c.IdCliente == idCliente
                                 select c).SingleOrDefault();

                    if (query != null)
                    {
                        context.Clientes.Remove(query);
                        int rows = context.SaveChanges();

                        if (rows > 0)
                        {
                            result.Correct = true;
                            result.ErrorMessage = "Cliente eliminado correctamente.";
                        }
                        else
                        {
                            result.Correct = false;
                            result.ErrorMessage = "No se pudo eliminar el cliente.";
                        }
                    }
                    else
                    {
                        result.Correct = false;
                        result.ErrorMessage = "Cliente no encontrado para eliminar.";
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
