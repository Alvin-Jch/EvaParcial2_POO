using EvaParcial2_POO.Datos.Entidades;
using System;
using System.Collections.Generic;
using System.Text;

namespace EvaParcial2_POO.Negocio.Clientes
{
    public class ClienteServicios
    {
        private readonly ClienteDatos datos = new ClienteDatos();

        public List<Cliente> Listar()
        {
            return datos.Listar();
        }

        public Cliente? ConsultarPorId(int id)
        {
            return datos.ConsultarPorId(id);
        }

        public string Registrar(Cliente cliente)
        {
            if (string.IsNullOrWhiteSpace(cliente.Cedula) ||
                string.IsNullOrWhiteSpace(cliente.Nombres) ||
                string.IsNullOrWhiteSpace(cliente.Apellidos) ||
                string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                return "Complete los campos obligatorios.";
            }

            if (datos.ExisteCedula(cliente.Cedula))
            {
                return "La cedula ya se encuentra registrada.";
            }

            datos.Registrar(cliente);

            return "Cliente registrado correctamente.";
        }

        public string Actualizar(Cliente cliente)
        {
            if (cliente.IdCliente <= 0)
                return "Seleccione un cliente valido.";

            if (string.IsNullOrWhiteSpace(cliente.Cedula) ||
                string.IsNullOrWhiteSpace(cliente.Nombres) ||
                string.IsNullOrWhiteSpace(cliente.Apellidos) ||
                string.IsNullOrWhiteSpace(cliente.Telefono))
            {
                return "Complete los campos obligatorios.";
            }

            if (datos.ExisteCedula(cliente.Cedula, cliente.IdCliente))
            {
                return "La cedula ya pertenece a otro cliente.";
            }

            if (datos.ConsultarPorId(cliente.IdCliente) == null)
            {
                return "El cliente no existe.";
            }

            datos.Actualizar(cliente);

            return "Cliente actualizado correctamente.";
        }

        public string Eliminar(int id)
        {
            if (datos.ConsultarPorId(id) == null)
                return "El cliente no existe.";

            if (datos.TieneContratos(id))
                return "No se puede eliminar porque tiene contratos relacionados.";

            datos.Eliminar(id);

            return "Cliente eliminado correctamente.";
        }
    }
}
