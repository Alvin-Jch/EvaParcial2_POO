using EvaParcial2_POO.Datos;
using EvaParcial2_POO.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Negocio.Clientes
{
    public class ClienteDatos
    {
        public List<Cliente> Listar()
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Clientes
                    .ToList();
            }
        }

        public Cliente? ConsultarPorId(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Clientes.Find(id);
            }
        }

        public bool ExisteCedula(string cedula, int idExcluir = 0)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Clientes.Any(c =>
                    c.Cedula == cedula &&
                    c.IdCliente != idExcluir);
            }
        }

        public void Registrar(Cliente cliente)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Clientes.Add(cliente);
                contexto.SaveChanges();
            }
        }

        public void Actualizar(Cliente cliente)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                contexto.Clientes.Update(cliente);
                contexto.SaveChanges();
            }
        }

        public bool TieneContratos(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                return contexto.Contratos
                    .Any(c => c.IdCliente == id);
            }
        }

        public void Eliminar(int id)
        {
            using (var contexto = Conexion.CrearContexto())
            {
                var cliente = contexto.Clientes.Find(id);

                if (cliente != null)
                {
                    contexto.Clientes.Remove(cliente);
                    contexto.SaveChanges();
                }
            }
        }
    }
}
