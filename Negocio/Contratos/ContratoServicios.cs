using EvaParcial2_POO.Datos.Entidades;
using EvaParcial2_POO.Negocio.Clientes;
using EvaParcial2_POO.Negocio.Vehiculos;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using EvaParcial2_POO.Datos;

namespace EvaParcial2_POO.Negocio.Contratos
{
    public class ContratoServicio
    {
        private readonly ContratoDatos datos = new ContratoDatos();
        private readonly ClienteDatos clientes = new ClienteDatos();
        private readonly VehiculoDatos vehiculos = new VehiculoDatos();

        public List<Contrato> Listar()
        {
            return datos.Listar();
        }

        public Contrato? ConsultarPorId(int id)
        {
            return datos.ConsultarPorId(id);
        }
        public List<Contrato> ListarPorCliente(int idCliente)
        {
            if (idCliente <= 0)
                return new List<Contrato>();

            return datos.ListarPorCliente(idCliente);
        }
        public string Registrar(Contrato contrato)
        {
            if (contrato.IdCliente <= 0 || contrato.IdVehiculo <= 0)
                return "Seleccione un cliente y un vehiculo.";

            if (contrato.FechaFin < contrato.FechaInicio)
                return "La fecha fin no puede ser anterior a la fecha inicio.";

            var cliente = clientes.ConsultarPorId(contrato.IdCliente);

            if (cliente == null)
                return "El cliente no existe.";

            var vehiculo = vehiculos.ConsultarPorId(contrato.IdVehiculo);

            if (vehiculo == null)
                return "El vehiculo no existe.";

            if (vehiculo.Estado != "DISPONIBLE")
                return "El vehiculo no se encuentra disponible.";

            if (datos.ExisteCruceFechas(
                contrato.IdVehiculo,
                contrato.FechaInicio,
                contrato.FechaFin))
            {
                return "El vehiculo ya tiene un contrato en esas fechas.";
            }

            int dias = contrato.FechaFin.DayNumber -
                       contrato.FechaInicio.DayNumber + 1;

            contrato.PrecioPorDia = vehiculo.PrecioPorDia;
            contrato.Total = dias * contrato.PrecioPorDia;
            contrato.FechaRegistro = DateTime.Now;
            contrato.Estado = "PENDIENTE";

            datos.Registrar(contrato);

            return "Contrato registrado correctamente.";
        }

        public string Actualizar(Contrato contrato)
        {
            if (contrato.IdContrato <= 0)
                return "Seleccione un contrato valido.";

            if (contrato.FechaFin < contrato.FechaInicio)
                return "La fecha fin no puede ser anterior a la fecha inicio.";

            if (datos.ConsultarPorId(contrato.IdContrato) == null)
                return "El contrato no existe.";

            if (clientes.ConsultarPorId(contrato.IdCliente) == null)
                return "El cliente no existe.";

            var vehiculo = vehiculos.ConsultarPorId(contrato.IdVehiculo);

            if (vehiculo == null)
                return "El vehiculo no existe.";

            if (vehiculo.Estado != "DISPONIBLE")
                return "El vehiculo no se encuentra disponible.";

            if (datos.ExisteCruceFechas(
                contrato.IdVehiculo,
                contrato.FechaInicio,
                contrato.FechaFin,
                contrato.IdContrato))
            {
                return "El vehiculo ya tiene otro contrato en esas fechas.";
            }

            int dias = contrato.FechaFin.DayNumber -
                       contrato.FechaInicio.DayNumber + 1;

            contrato.PrecioPorDia = vehiculo.PrecioPorDia;
            contrato.Total = dias * contrato.PrecioPorDia;

            datos.Actualizar(contrato);

            return "Contrato actualizado correctamente.";
        }

        public string Eliminar(int id)
        {
            if (datos.ConsultarPorId(id) == null)
                return "El contrato no existe.";

            if (datos.TienePagos(id))
                return "No se puede eliminar porque tiene pagos asociados.";

            datos.Eliminar(id);

            return "Contrato eliminado correctamente.";
        }
    }
}
